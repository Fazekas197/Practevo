import type { BaseEntity, StudyArea, Instrument } from "./common";

export interface Plan extends BaseEntity {
	start_date: string;
	end_date: string;
	completion_date?: string;
	study_areas: StudyArea[];
	instrument: Instrument;
	is_completed: boolean;
	objectives?: PlanObjective[];
}

export interface PlanObjective extends BaseEntity {
	content: string;
	is_completed: boolean;
}
