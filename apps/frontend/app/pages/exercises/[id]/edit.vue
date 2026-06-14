<script setup lang="ts">
	import { motion } from "motion-v";
	import type { CreateExercisePayload } from "~/types/exercises";
	import type { ExerciseFormState } from "~/components/Form/Exercise.vue";

	const route = useRoute();
	const router = useRouter();
	const exerciseStore = useExerciseStore();

	const exerciseId = Number(route.params.id);
	const exercise = exerciseStore.getExerciseById(exerciseId);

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

		await exerciseStore.updateExercise(exerciseId, payload);
		router.push(`/exercises/${exerciseId}`);
	};

	useSeoMeta({
		title: exercise?.name ? `Edit ${exercise.name} | Practevo` : 'Edit Exercise | Practevo',
		description: exercise?.name ? `Modify the steps, tips, and details of the ${exercise.name} exercise.` : 'Edit your practice exercise instructions and tips.',
		robots: 'noindex, nofollow',
		ogTitle: exercise?.name ? `Edit ${exercise.name} | Practevo` : 'Edit Exercise | Practevo',
		ogDescription: exercise?.name ? `Modify the steps, tips, and details of the ${exercise.name} exercise.` : 'Edit your practice exercise instructions and tips.',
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
			:title="`Edit Exercise: ${exercise?.name}`"
			description="Something wrong? Modify the exercise."
		/>

		<FormExercise :exercise="exercise" @submit="onSubmit" :loading="exerciseStore.loading" />
	</motion.div>
</template>
