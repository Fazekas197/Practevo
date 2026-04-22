import type { Exercise } from "~/types/exercises";

export const useExerciseStore = defineStore("exercise", () => {
	const exercises = ref<Exercise[]>([]);

	const addExercise = (exercise: Omit<Exercise, "id" | "data_creare">) => {
		const newExercise: Exercise = {
			...exercise,
			id: exercises.value.length + 1,
			data_creare: new Date().toISOString(),
		};
		exercises.value.push(newExercise);
		return newExercise;
	};

	const getExerciseById = (id: number) => {
		return exercises.value.find((e) => e.id === id);
	};

	return {
		exercises,
		addExercise,
		getExerciseById,
	};
});
