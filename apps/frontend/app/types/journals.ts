import type { BaseEntity, JournalType } from "./common";

export interface Journal extends BaseEntity {
	plan_id: number;
	journal_type: JournalType;
	total_time: number;
	instrument_name: string;
	journal_exercises: JournalExercise[];
}

export interface JournalExercise {
	id: number;
	client_id?: string;
	exercise_id?: number;
	name?: string;
	description?: string;
	bpm?: number;
	notes?: string;
	study_time: number;
}

export interface CreateJournalPayload {
	plan_id: number;
	journal_type: JournalType;
}

export interface CreateJournalExercisePayload {
	exercise_id?: number;
	name?: string;
	description?: string;
	study_time: number;
	bpm: number;
	notes?: string;
}
