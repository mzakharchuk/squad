import React, { useEffect, useMemo, useState } from "react";
import type { SquadResponse, Player } from "./types";
import { fetchSquad } from "./api";

const NICK_HELP = [
  ["The Hammers", "West Ham United"],
  ["Red Devils", "Manchester United"],
  ["Gunners", "Arsenal"],
  ["Spurs", "Tottenham Hotspur"],
  ["Toffees", "Everton"],
];

export default function App() {
  const [q, setQ] = useState<string>("Manchester United");
  const [loading, setLoading] = useState(false);
  const [err, setErr] = useState<string | null>(null);
  const [data, setData] = useState<SquadResponse | null>(null);

  async function search(team: string) {
    setLoading(true); setErr(null);
    try {
      const res: SquadResponse = await fetchSquad(team);
      setData(res);
    } catch (e: any) {
      setErr(e.message ?? "Something went wrong");
      setData(null);
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => { search(q); }, []);

  const teamTitle = useMemo(() => data ? `${data.teamName} (${data.players.length})` : "—", [data]);

  return (
    <div className="container">
      <h1 style={{ marginBottom: 4 }}>Premier League Squad Lookup</h1>
      <p className="muted" style={{ marginTop: 0 }}>Search by club name or nickname (bonus). e.g. “The Hammers”.</p>

      <div className="row" style={{ margin: "16px 0" }}>
        <input
          placeholder="Type a club name or nickname…"
          value={q}
          onChange={e => setQ(e.target.value)}
          onKeyDown={e => { if (e.key === "Enter") search(q) }}
          style={{ flex: 1 }}
        />
        <button onClick={() => search(q)}>Search</button>
      </div>

      {!!err && (
        <div className="card" style={{ borderColor: "#7f1d1d", background: "#111827", marginBottom: 16 }}>
          <strong>Error:</strong> {err}
        </div>
      )}

      {loading && (
        <div className="card center" style={{ height: 120, marginBottom: 16 }}>
          Loading…
        </div>
      )}

      {data && !loading && (
        <>
          <div className="row" style={{ alignItems: "center", justifyContent: "space-between", marginBottom: 12 }}>
            <h2 style={{ margin: 0 }}>{teamTitle}</h2>
            <span className="pill">Query: “{data.queryUsed}”</span>
          </div>

          <div className="grid">
            {data.players.map((p: Player, i) => (
              <div key={i} className="card">
                <div className="row" style={{ gap: 12 }}>
                  <img
                    src={p.photoUrl || "https://media.api-sports.io/football/players/0.png"}
                    alt={`${p.firstName} ${p.lastName}`}
                    width={84} height={84}
                    loading="lazy"
                  />
                  <div>
                    <div style={{ fontSize: 18, fontWeight: 600 }}>{p.firstName} {p.lastName}</div>
                    <div className="muted" style={{ fontSize: 13, marginTop: 4 }}>
                      {p.position || "—"}
                    </div>
                    <div className="muted" style={{ fontSize: 13, marginTop: 4 }}>
                      {p.dateOfBirth ? new Date(p.dateOfBirth).toLocaleDateString() : "DOB —"}
                    </div>
                  </div>
                </div>
              </div>
            ))}
          </div>

          <div style={{ marginTop: 24 }} className="muted">
            Try nicknames: {NICK_HELP.map(([n, c], i) => (
              <React.Fragment key={n}>
                <a href="#" onClick={(e) => { e.preventDefault(); setQ(n); search(n); }}>{n}</a>{i < NICK_HELP.length - 1 ? ", " : ""}
              </React.Fragment>
            ))}
          </div>
        </>
      )}
    </div>
  );
}
