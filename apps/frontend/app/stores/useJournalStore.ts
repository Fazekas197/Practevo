import type { Journal, JournalExercise } from "~/types/journals";
import type { JournalType } from "~/types/common";

export const useJournalStore = defineStore("journal", () => {
	const journals = ref<Journal[]>([]);
	let nextId = 1;

	const addJournal = (plan_id: number, journal_type: JournalType) => {
		const newJournal: Journal = {
			id: journals.value.length + 1,
			plan_id,
			journal_type,
			total_time: 0,
			journal_exercises: [],
			created_at: formatDate(new Date()),
		};
		journals.value.push(newJournal);
		return newJournal;
	};

	const deleteJournal = (journalId: number) => {
		journals.value = journals.value.filter((j) => j.id !== journalId);
	};

	const deletePlanJournals = (planId: number) => {
		journals.value = journals.value.filter((j) => j.plan_id !== planId);
	};

	const addJournalExercise = (
		journalId: number,
		exercise: Omit<JournalExercise, "id" | "created_at">,
	) => {
		const journal = getJournalById(journalId);
		if (journal) {
			journal.journal_exercises.push({
				...exercise,
				id: nextId++,
				created_at: formatDate(new Date()),
			});
			journal.total_time += Number(exercise.study_time);
		}
	};

	const removeJournalExercise = (journalId: number, id: number) => {
		const journal = getJournalById(journalId);
		if (journal) {
			const exerciseToRemove = journal.journal_exercises.find(
				(j) => j.id === id,
			);
			if (exerciseToRemove) {
				journal.total_time -= Number(exerciseToRemove.study_time);
			}
			journal.journal_exercises = journal.journal_exercises.filter(
				(j) => j.id !== id,
			);
		}
	};

	const getJournalById = (id: number) => {
		return journals.value.find((j) => j.id === id);
	};

	const getJournalsByPlanId = (id: number) => {
		return journals.value.filter((j) => j.plan_id === id);
	};

	return {
		journals,
		addJournal,
		getJournalsByPlanId,
		getJournalById,
		addJournalExercise,
		removeJournalExercise,
		deleteJournal,
		deletePlanJournals,
	};
});
