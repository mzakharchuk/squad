export type Player = {
  firstName: string;
  lastName: string;
  dateOfBirth: string | null; // ISO or null
  position: string;
  photoUrl: string;
};

export type SquadResponse = {
  teamId: string;
  teamName: string;
  queryUsed: string;
  players: Player[];
};