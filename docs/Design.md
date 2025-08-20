High-Level Design

Flow

User enters a club name or nickname.

Frontend calls GET /api/squad?team=<query>.

Middleware resolves nicknames → canonical club, and either:

Uses known EPL team IDs (fast path), or

Searches the provider by name (fallback).

Provider fetches season 2024/25 EPL players and normalizes to PlayerDto:

photoUrl, firstname, lastname, birth.date, position

Frontend renders a responsive grid of player cards.


The provider interface lets you swap data sources (API-Football today, another feed tomorrow) without touching the UI.

Key considerations

Freshness: live provider targets the current EPL season (league=39, season=2024) and paginates if needed.

Resilience: mock provider ensures the app always runs; the API returns 400 with helpful messages on invalid input.

CORS: enabled for simple cross-origin calls from GitHub Pages.

CI/CD: two workflows keep frontend and backend independently deployable.

Extending

Add more nicknames/aliases in ClubResolver.cs.

Introduce Redis caching in the API to reduce upstream calls.

Add unit tests around provider normalization.

Add filters on the UI (position, age).

Internationalize dates and labels.