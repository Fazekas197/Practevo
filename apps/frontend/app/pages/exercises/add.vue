<script setup lang="ts">
	import { motion } from "motion-v";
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

	useSeoMeta({
		title: 'Add Exercise | Practevo',
		description: 'Create a new practice exercise with step-by-step instructions and tips.',
		robots: 'noindex, nofollow',
		ogTitle: 'Add Exercise | Practevo',
		ogDescription: 'Create a new practice exercise with step-by-step instructions and tips.',
		ogType: 'website',
		ogSiteName: 'Practevo',
		twitterCard: 'summary',
	});
</script>

<template>
	<motion.div
		class="space-y-7 lg:space-y-10 max-w-3xl"
		:initial="{ opacity: 0, y: 20 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.4 }"
	>
		<PageHeader
			title="Add New Exercise"
			description="Define a new practice routine. Focus on clarity and flow."
		/>

		<FormExercise @submit="onSubmit" :loading="exerciseStore.loading" />
	</motion.div>
</template>
