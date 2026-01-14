import { configurations } from './general.js';

/**
 * Constrói query string a partir de objeto
 */
function buildQuery(params) {
    if (!params) return '';
    const query = new URLSearchParams();
    Object.entries(params).forEach(([key, value]) => {
        if (value !== undefined && value !== null) query.append(key, value);
    });
    const str = query.toString();
    return str ? `?${str}` : '';
}

/**
 * Cache GET avançado com expiração
 */
const getCache = new Map();
function setCache(key, data, ttl = configurations.cacheTTL) {
    getCache.set(key, { data, expires: Date.now() + ttl });
}
function getCached(key) {
    const cached = getCache.get(key);
    if (!cached) return null;
    if (cached.expires < Date.now()) {
        getCache.delete(key);
        return null;
    }
    return cached.data;
}

/**
 * Eventos globais para sucesso/erro
 */
const listeners = { success: [], error: [] };
function emit(event, data) {
    (listeners[event] || []).forEach(fn => fn(data));
}
export function onApiSuccess(fn) { listeners.success.push(fn); }
export function onApiError(fn) { listeners.error.push(fn); }

/**
 * JWT token getter/setter (localStorage)
 */
function getToken() {
    return localStorage.getItem('jwtToken');
}
function setToken(token) {
    localStorage.setItem('jwtToken', token);
}

/**
 * Atualiza token automaticamente
 * Pode ser chamado no login ou refresh
 */
async function refreshToken() {
    const token = getToken();
    if (!token) return;

    // Exemplo simples: refresh via endpoint
    try {
        const res = await fetch('/api/auth/refresh', {
            method: 'POST',
            headers: { 'Authorization': `Bearer ${token}` }
        });
        if (res.ok) {
            const data = await res.json();
            setToken(data.token);
        }
    } catch (err) {
        console.warn('Falha ao atualizar token', err);
    }
}

/**
 * API helper com suporte a GET/POST/PUT/DELETE, retries, timeout, cache e JWT
 * Uso:
 * const data = await api.get('/endpoint', { params: { q: 'search', useCache: true } });
 * const created = await api.post('/endpoint', { name: 'Item' });
 * const updated = await api.put('/endpoint/1', { name: 'Updated' });
 * await api.delete('/endpoint/1');
 * 
 */
export const api = {
    defaultHeaders: { 'Content-Type': 'application/json' },

    async get(url, { params, retries = configurations.retries, useCache = true, headers } = {}) {
        const fullUrl = url + buildQuery(params);
        if (useCache) {
            const cached = getCached(fullUrl);
            if (cached) return cached;
        }
        const result = await api.request(fullUrl, { method: 'GET', headers }, { retries });
        if (useCache) setCache(fullUrl, result);
        return result;
    },

    async post(url, data, { retries = configurations.retries, headers } = {}) {
        return api.request(url, { method: 'POST', body: JSON.stringify(data), headers }, { retries });
    },

    async put(url, data, { retries = configurations.retries, headers } = {}) {
        return api.request(url, { method: 'PUT', body: JSON.stringify(data), headers }, { retries });
    },

    async delete(url, { params, retries = configurations.retries, headers } = {}) {
        const fullUrl = url + buildQuery(params);
        return api.request(fullUrl, { method: 'DELETE', headers }, { retries });
    },

    async request(url, options = {}, { retries = 0 } = {}) {
        const controller = new AbortController();
        const timeoutId = setTimeout(() => controller.abort(), configurations.timeouTime);

        try {
            await refreshToken();
            const token = getToken();
            options.headers = {
                ...api.defaultHeaders,
                ...(options.headers || {}),
                ...(token ? { Authorization: `Bearer ${token}` } : {})
            };
            options.signal = controller.signal;

            const response = await fetch(url, options);

            if (!response.ok) {
                const error = new Error(`HTTP ${response.status}: ${response.statusText}`);
                error.status = response.status;
                throw error;
            }

            const text = await response.text();
            let data;
            try { data = JSON.parse(text || '{}'); } catch { data = text; }

            emit('success', { url, data });
            return data;

        } catch (err) {
            if (retries > 0) {
                console.warn(`Retrying ${url} (${retries} left)`);
                return api.request(url, options, { retries: retries - 1 });
            }

            emit('error', { url, error: err });
            console.error(`[API ERROR] ${url}`, err);
            throw err;
        } finally {
            clearTimeout(timeoutId);
        }
    },

    clearCache(url) { url ? getCache.delete(url) : getCache.clear(); }
};
