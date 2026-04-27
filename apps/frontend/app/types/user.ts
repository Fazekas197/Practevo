import type { BaseEntity, Instrument } from "./common";

export interface User extends Omit<BaseEntity, "id"> {
	id: string;
	last_name: string;
	first_name: string;
	onboarded: boolean;
	disponibility: number;
	user_instruments: Instrument[];
}
