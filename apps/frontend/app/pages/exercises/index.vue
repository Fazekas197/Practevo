<script setup lang="ts">
	const exerciseStore = useExerciseStore();
	callOnce(() => exerciseStore.fetchExercises());

	useSeoMeta({
		title: 'Exercises | Practevo',
		description: 'Browse your personal exercise database and find routines to add to your practice sessions.',
		robots: 'noindex, nofollow',
		ogTitle: 'Exercises | Practevo',
		ogDescription: 'Browse your personal exercise database and find routines to add to your practice sessions.',
		ogType: 'website',
		ogSiteName: 'Practevo',
		twitterCard: 'summary',
	});
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<PageHeader
			title="Exercises Database"
			description="Curate your personal technical repertoire."
		/>
		<UButton
			icon="i-lucide-plus"
			label="Add Exercise"
			to="/exercises/add"
			class="w-fit rounded-xl px-8! py-2! font-semibold"
		/>

		<div
			v-if="exerciseStore.loading"
			class="flex flex-col md:flex-row md:flex-wrap gap-4 lg:gap-6"
		>
			<div
				v-for="i in 1"
				:key="i"
				class="w-full lg:max-w-xs p-4 lg:p-6 rounded-2xl bg-bg-secondary space-y-4"
			>
				<USkeleton class="h-6 w-20" />
				<USkeleton class="h-8 w-3/4" />
				<USkeleton class="h-16 w-full" />
				<USkeleton class="h-6 w-24" />
			</div>
		</div>

		<div
			v-else
			class="flex flex-col md:flex-row md:flex-wrap gap-4 lg:gap-6"
		>
			<ExerciseCard
				v-for="exercise in exerciseStore.exercises"
				:key="exercise.id"
				:type="exercise.study_area?.name ?? 'Uncategorized'"
				:title="exercise.name"
				:description="exercise.description"
				:to="`/exercises/${exercise.id}`"
			/>
		</div>
	</div>
</template>
