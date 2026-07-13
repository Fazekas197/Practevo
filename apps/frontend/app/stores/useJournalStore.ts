import type {
	Journal,
	JournalExercise,
	CreateJournalPayload,
	CreateJournalExercisePayload,
} from "~/types/journals";

export const useJournalStore = defineStore("journal", () => {
	const journals = ref<Journal[]>([]);
	const loading = ref(false);
	const error = ref<string | null>(null);

	const { apiFetch } = useApiFetch();

	const fetchJournals = async () => {
		loading.value = true;
		error.value = null;
		try {
			const data = await apiFetch<Journal[]>("/journal");
			journals.value = data.sort((a, b) => new Date(b.created_at).getTime() - new Date(a.created_at).getTime());
		} catch (e: any) {
			error.value = e.message || "Failed to fetch journals";
			console.error("fetchJournals error:", e);
		} finally {
			loading.value = false;
		}
	};

	const addJournal = async (payload: CreateJournalPayload) => {
		loading.value = true;
		error.value = null;
		try {
			const savedJournal = await apiFetch<Journal>("/journal", {
				method: "POST",
				body: payload,
			});

			journals.value.unshift(savedJournal);
			return savedJournal;
		} catch (e: any) {
			error.value = e.message || "Failed to create journal";
			console.error("addJournal error:", e);
			return null;
		} finally {
			loading.value = false;
		}
	};

	const deleteJournal = async (journalId: number) => {
		loading.value = true;
		error.value = null;

		try {
			await apiFetch(`/journal/${journalId}`, { method: "DELETE" });
			journals.value = journals.value.filter((j) => j.id !== journalId);
		} catch (e: any) {
			error.value = e.message || "Failed to delete journal";
			console.error("deleteJournal error:", e);
		} finally {
			loading.value = false;
		}
	};

	const deletePlanJournals = (planId: number) => {
		journals.value = journals.value.filter((j) => j.plan_id !== planId);
	};

	const addJournalExercise = async (
		journalId: number,
		payload: CreateJournalExercisePayload,
	) => {
		error.value = null;

		const journal = getJournalById(journalId);
		if (!journal) return;

		// Optimistic: add temp entry immediately
		const tempId = -(Date.now());
		const clientId = crypto.randomUUID();
		const tempExercise: JournalExercise = {
			id: tempId,
			client_id: clientId,
			exercise_id: payload.exercise_id,
			name: payload.name,
			description: payload.description,
			study_time: payload.study_time,
			bpm: payload.bpm,
			notes: payload.notes,
		};
		journal.journal_exercises.push(tempExercise);
		journal.total_time += Number(payload.study_time);

		try {
			const savedExercise = await apiFetch<JournalExercise>(
				`/journal/${journalId}/exercise`,
				{
					method: "POST",
					body: payload,
				},
			);

			// Replace temp with real server data, preserving client_id for stable keying
			const idx = journal.journal_exercises.findIndex(
				(je) => je.id === tempId,
			);
			if (idx !== -1) {
				journal.journal_exercises[idx] = { ...savedExercise, client_id: clientId };
			}
		} catch (e: any) {
			// Rollback: remove the temp entry
			journal.journal_exercises = journal.journal_exercises.filter(
				(je) => je.id !== tempId,
			);
			journal.total_time -= Number(payload.study_time);
			error.value = e.message || "Failed to add journal exercise";
			console.error("addJournalExercise error:", e);
		}
	};

	const removeJournalExercise = async (
		journalId: number,
		exerciseId: number,
	) => {
		error.value = null;

		const journal = getJournalById(journalId);
		let previousExercises: JournalExercise[] | undefined;
		let previousTotalTime: number | undefined;

		// Optimistic update
		if (journal) {
			previousExercises = [...journal.journal_exercises];
			previousTotalTime = journal.total_time;
			const exerciseToRemove = journal.journal_exercises.find(
				(je) => je.id === exerciseId,
			);
			if (exerciseToRemove) {
				journal.total_time -= Number(exerciseToRemove.study_time);
			}
			journal.journal_exercises = journal.journal_exercises.filter(
				(je) => je.id !== exerciseId,
			);
		}

		try {
			await apiFetch(`/journal/${journalId}/exercise/${exerciseId}`, {
				method: "DELETE",
			});
		} catch (e: any) {
			// Rollback
			if (journal && previousExercises !== undefined) {
				journal.journal_exercises = previousExercises;
				journal.total_time = previousTotalTime!;
			}
			error.value = e.message || "Failed to remove journal exercise";
			console.error("removeJournalExercise error:", e);
		}
	};

	const updateJournalExercise = async (
		journalId: number,
		exerciseId: number,
		payload: CreateJournalExercisePayload,
	) => {
		error.value = null;

		const journal = getJournalById(journalId);
		if (!journal) return;

		// Save previous state for rollback
		const idx = journal.journal_exercises.findIndex(
			(je) => je.id === exerciseId,
		);
		if (idx === -1) return;

		const currentExercise = journal.journal_exercises[idx]!;
		const previousExercise: JournalExercise = { ...currentExercise };
		const previousTotalTime = journal.total_time;

		// Optimistic update
		const timeDifference =
			Number(payload.study_time) - Number(previousExercise.study_time);
		journal.total_time += timeDifference;
		journal.journal_exercises[idx] = {
			id: currentExercise.id,
			client_id: currentExercise.client_id,
			exercise_id: payload.exercise_id,
			name: payload.name,
			description: payload.description,
			study_time: payload.study_time,
			bpm: payload.bpm,
			notes: payload.notes,
		};

		try {
			const savedExercise = await apiFetch<JournalExercise>(
				`/journal/${journalId}/exercise/${exerciseId}`,
				{
					method: "PUT",
					body: payload,
				},
			);

			// Replace with server data
			const currentIdx = journal.journal_exercises.findIndex(
				(je) => je.id === exerciseId,
			);
			if (currentIdx !== -1) {
				journal.journal_exercises[currentIdx] = {
					...savedExercise,
					client_id: journal.journal_exercises[currentIdx]!.client_id,
				};
			}
		} catch (e: any) {
			// Rollback
			journal.journal_exercises[idx] = previousExercise;
			journal.total_time = previousTotalTime;
			error.value = e.message || "Failed to update journal exercise";
			console.error("updateJournalExercise error:", e);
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
		loading,
		error,
		fetchJournals,
		addJournal,
		getJournalsByPlanId,
		getJournalById,
		addJournalExercise,
		updateJournalExercise,
		removeJournalExercise,
		deleteJournal,
		deletePlanJournals,
	};
});
