import type { BaseEntity, JournalType } from "./common";
import type { Exercise } from "./exercises";

export interface Journal extends BaseEntity {
	plan_id: number;
	journal_type: JournalType;
	total_time: number;
	journal_exercises: JournalExercise[];
}

export interface JournalExercise extends BaseEntity {
	exercise?: Exercise;
	custom_name?: string;
	custom_description?: string;
	bpm?: number;
	notes?: string;
	study_time: number;
}
