import type { Exercise } from "~/types/exercises";

export const useExerciseStore = defineStore("exercise", () => {
	const exercises = ref<Exercise[]>([]);

	const addExercise = (exercise: Omit<Exercise, "id" | "created_at">) => {
		const newExercise: Exercise = {
			...exercise,
			id: exercises.value.length + 1,
			created_at: formatDate(new Date()),
		};
		exercises.value.push(newExercise);
		return newExercise;
	};

	const updateExercise = (
		id: number,
		data: Omit<Exercise, "id" | "created_at">,
	) => {
		const index = exercises.value.findIndex((e) => e.id === id);
		const existing = exercises.value[index];
		if (!existing) return;

		exercises.value[index] = {
			...existing,
			...data,
			id: existing.id,
			created_at: existing.created_at,
		};

		return exercises.value[index];
	};

	const deleteExercise = (id: number) => {
		exercises.value = exercises.value.filter((e) => e.id !== id);
	};

	const getExerciseById = (id: number) => {
		return exercises.value.find((e) => e.id === id);
	};

	return {
		exercises,
		addExercise,
		updateExercise,
		getExerciseById,
		deleteExercise,
	};
});
