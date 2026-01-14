// wwwroot/js/general.js

// Configurações globais
export const configurations = {
    timeouTime: 15000,   // Timeout das requisições
    retries: 2,          // Número de retries
    cacheTTL: 60000,      // TTL cache GET em ms
};

// Rotas da API (centralizadas)
export const fetchRoutes = {
    user: {
        create: '/api/user/create',
        update: '/api/user/update',
        list: '/api/user',
        delete: '/api/user'
    },
    auth: {
        login: '/api/auth/login',
        refresh: '/api/auth/refresh'
    },
    products: {
        list: '/api/products',
        create: '/api/products/create'
    }
};

// Configs de plugins (Choices.js, Select, etc)
export const choicesConfig = {
    removeItemButton: true,
    addItems: true,
    addChoices: true,
    duplicateItemsAllowed: false,
    placeholderValue: 'Digite e pressione Enter'
};

// Helpers reutilizáveis
export function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

export function formatDate(date) {
    return new Date(date).toLocaleDateString();
}
