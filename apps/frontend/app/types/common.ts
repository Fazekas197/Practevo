export interface Instrument {
	id: number;
	denumire: string;
}

export interface StudyArea {
	id: number;
	denumire: string;
}

export type JournalType = "Core Concepts" | "Creativity" | "Application";

export type PlanStatus = "active" | "completed";

export interface BaseEntity {
	id: number;
	data_creare: string;
}
