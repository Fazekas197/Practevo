export interface Instrument {
	id: number;
	name: string;
}

export interface StudyArea {
	id: number;
	name: string;
}

export type JournalType = "Core Concepts" | "Creativity" | "Application";

export interface BaseEntity {
	id: number;
	created_at: string;
}
