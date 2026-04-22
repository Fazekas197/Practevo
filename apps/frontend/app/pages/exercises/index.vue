<script setup lang="ts">
	const exerciseStore = useExerciseStore();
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

		<div class="flex flex-col md:flex-row md:flex-wrap gap-4 lg:gap-6">
			<ExerciseCard
				v-for="exercise in exerciseStore.exercises"
				:key="exercise.id"
				:type="exercise.study_area.denumire"
				:title="exercise.name"
				:description="exercise.description"
				:to="`/exercises/${exercise.id}`"
			/>
		</div>
	</div>
</template>
