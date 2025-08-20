const API_BASE = import.meta.env.VITE_API_BASE ?? "http://localhost:5000";

export async function fetchSquad(team: string) {
  const url = `${API_BASE}/api/squad?team=${encodeURIComponent(team)}`;
  const res = await fetch(url, { headers: { "Accept": "application/json" } });
  if (!res.ok) {
    const msg = await res.text();
    throw new Error(msg || `Request failed (${res.status})`);
  }
  return (await res.json());
}