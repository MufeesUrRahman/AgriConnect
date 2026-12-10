export const API = {
 farmer: import.meta.env.VITE_FARMER_API ?? 'https://localhost:7001',
 supplier: import.meta.env.VITE_SUPPLIER_API ?? 'https://localhost:7011',
 officer: import.meta.env.VITE_OFFICER_API ?? 'https://localhost:7021',
 admin: import.meta.env.VITE_ADMIN_API ?? 'https://localhost:7031',
 gateway: import.meta.env.VITE_GATEWAY_API ?? 'https://localhost:7041'
};
export async function getJson<T>(url:string):Promise<T>{ const r=await fetch(url); if(!r.ok) throw new Error(`${r.status} ${r.statusText}`); return r.json(); }
