import type { BaseEntity, StudyArea, Instrument } from "./common";

export interface Plan extends BaseEntity {
	start_date: string;
	end_date: string;
	finish_date?: string;
	study_areas: StudyArea[];
	instrument: Instrument;
	is_completed: boolean;
	objectives?: PlanObjective[];
}

export interface PlanObjective extends BaseEntity {
	objective: string;
	is_completed: boolean;
}

export interface CreatePlanPayload {
	start_date: string;
	end_date: string;
	objectives: string[];
	instrument_id: number;
	study_area_ids: number[];
}
