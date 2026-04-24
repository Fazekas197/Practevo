<script setup lang="ts">
	import type { Exercise } from "~/types/exercises";
	import type { ExerciseFormState } from "~/components/Form/Exercise.vue";

	const exerciseStore = useExerciseStore();
	const router = useRouter();

	const onSubmit = (state: ExerciseFormState) => {
		if (!state.studyArea) return;

		const exerciseData: Omit<Exercise, "id" | "created_at"> = {
			name: state.name,
			description: state.description,
			study_area: state.studyArea,
			ai_generated: false,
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
				exercise_id: 0,
			})),
		};

		exerciseStore.addExercise(exerciseData);
		router.push("/exercises");
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			title="Add New Exercise"
			description="Define a new practice routine. Focus on clarity and flow."
		/>

		<FormExercise @submit="onSubmit" />
	</div>
</template>
