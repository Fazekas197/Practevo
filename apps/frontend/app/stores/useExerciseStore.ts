import type { Exercise, CreateExercisePayload } from "~/types/exercises";

export const useExerciseStore = defineStore("exercise", () => {
	const exercises = ref<Exercise[]>([]);
	const loading = ref(false);
	const error = ref<string | null>(null);

	const { apiFetch } = useApiFetch();
	const metadataStore = useMetadataStore();

	// ─── Fetch all (initial page load) ───
	const fetchExercises = async () => {
		loading.value = true;
		error.value = null;
		try {
			exercises.value = await apiFetch<Exercise[]>("/exercise");
		} catch (e: any) {
			error.value = e.message || "Failed to fetch exercises";
			console.error("fetchExercises error:", e);
		} finally {
			loading.value = false;
		}
	};

	// ─── Create (optimistic insert after server confirms) ───
	const addExercise = async (payload: CreateExercisePayload) => {
		loading.value = true;
		error.value = null;
		try {
			const result = await apiFetch<{
				message: string;
				exerciseId: number;
			}>("/exercise", { method: "POST", body: payload });

			// Look up the full StudyArea from the already-cached metadata
			const studyArea =
				metadataStore.studyAreas.find(
					(sa) => sa.id === payload.studyAreaId,
				) ?? null;

			// Build the Exercise locally — no refetch needed
			const newExercise: Exercise = {
				id: result.exerciseId,
				created_at: new Date().toISOString(),
				name: payload.name,
				description: payload.description ?? "",
				steps: payload.steps,
				exercise_tips: payload.tips.map((content, i) => ({
					order_nr: i + 1,
					content,
				})),
				study_area: studyArea,
			};

			exercises.value.unshift(newExercise);
		} catch (e: any) {
			error.value = e.message || "Failed to create exercise";
			console.error("addExercise error:", e);
		} finally {
			loading.value = false;
		}
	};

	// ─── Update (optimistic local update after server confirms) ───
	const updateExercise = async (
		id: number,
		payload: CreateExercisePayload,
	) => {
		loading.value = true;
		error.value = null;
		try {
			await apiFetch(`/exercise/${id}`, {
				method: "PUT",
				body: payload,
			});

			const studyArea =
				metadataStore.studyAreas.find(
					(sa) => sa.id === payload.studyAreaId,
				) ?? null;

			const index = exercises.value.findIndex((e) => e.id === id);
			const existing = exercises.value[index];
			if (index !== -1 && existing) {
				exercises.value[index] = {
					id: existing.id,
					created_at: existing.created_at,
					name: payload.name,
					description: payload.description ?? "",
					steps: payload.steps,
					exercise_tips: payload.tips.map((content, i) => ({
						order_nr: i + 1,
						content,
					})),
					study_area: studyArea,
				};
			}
		} catch (e: any) {
			error.value = e.message || "Failed to update exercise";
			console.error("updateExercise error:", e);
		} finally {
			loading.value = false;
		}
	};

	// ─── Delete (local removal after server confirms) ───
	const deleteExercise = async (id: number) => {
		loading.value = true;
		error.value = null;
		try {
			await apiFetch(`/exercise/${id}`, { method: "DELETE" });
			exercises.value = exercises.value.filter((e) => e.id !== id);
		} catch (e: any) {
			error.value = e.message || "Failed to delete exercise";
			console.error("deleteExercise error:", e);
		} finally {
			loading.value = false;
		}
	};

	const getExerciseById = (id: number) => {
		return exercises.value.find((e) => e.id === id);
	};

	return {
		exercises,
		loading,
		error,
		fetchExercises,
		addExercise,
		updateExercise,
		getExerciseById,
		deleteExercise,
	};
});
