<script setup lang="ts">
	import type { CreateExercisePayload } from "~/types/exercises";
	import type { ExerciseFormState } from "~/components/Form/Exercise.vue";

	const exerciseStore = useExerciseStore();
	const router = useRouter();

	const onSubmit = async (state: ExerciseFormState) => {
		if (!state.studyArea) return;

		const payload: CreateExercisePayload = {
			name: state.name,
			description: state.description,
			studyAreaId: state.studyArea.id,
			steps: state.steps.map((s, idx) => ({
				content: s.content,
				order_number: idx + 1,
				sub_steps: s.sub_steps?.map((ss, ssIdx) => ({
					content: ss.content,
					order_number: ssIdx + 1,
				})),
			})),
			tips: state.tips.map((t) => t.content),
		};

		await exerciseStore.addExercise(payload);
		router.push("/exercises");
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			title="Add New Exercise"
			description="Define a new practice routine. Focus on clarity and flow."
		/>

		<FormExercise @submit="onSubmit" :loading="exerciseStore.loading" />
	</div>
</template>
