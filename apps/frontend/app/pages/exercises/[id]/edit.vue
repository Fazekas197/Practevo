<script setup lang="ts">
	import type { Exercise } from "~/types/exercises";
	import type { ExerciseFormState } from "~/components/Form/Exercise.vue";

	const route = useRoute();
	const router = useRouter();
	const exerciseStore = useExerciseStore();

	const exerciseId = Number(route.params.id);
	const exercise = exerciseStore.getExerciseById(exerciseId);

	const onSubmit = (state: ExerciseFormState) => {
		if (!state.studyArea) return;

		const exerciseData: Omit<Exercise, "id" | "created_at"> = {
			name: state.name,
			description: state.description,
			study_area: state.studyArea,
			ai_generated: exercise?.ai_generated ?? false,
			steps: state.steps.map((s, idx) => ({
				...s,
				order_number: idx + 1,
				sub_steps: s.sub_steps?.map((ss, ssIdx) => ({
					...ss,
					order_number: ssIdx + 1,
				})),
			})),
			tips: state.tips.map((t, idx) => ({
				...t,
				id: 0,
				created_at: new Date().toISOString(),
				order_number: idx + 1,
				exercise_id: exerciseId,
			})),
		};

		exerciseStore.updateExercise(exerciseId, exerciseData);
		router.push(`/exercises/${exerciseId}`);
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			:title="`Edit Exercise: ${exercise?.name}`"
			description="Something wrong? Modify the exercise."
		/>

		<FormExercise :exercise="exercise" @submit="onSubmit" />
	</div>
</template>
