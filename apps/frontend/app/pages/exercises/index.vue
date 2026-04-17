<script setup lang="ts">
	const exercises = [
		{
			id: 1,
			type: "Technique",
			title: "Chromatic Speed Burst",
			description:
				"Short, high-intensity finger movement drills for muscle memory development.Short, high-intensity finger movement drills for muscle memory development.Short, high-intensity finger movement drills for muscle memory development.Short, high-intensity finger movement drills for muscle memory development.",
			link: "/",
		},
		{
			id: 2,
			type: "Creativity",
			title: "Melodic Substitution",
			description:
				"Replacing standard chord tones with extensions to build creative improvisations.",
			link: "/",
		},
		{
			id: 3,
			type: "Rhythm",
			title: "Syncopated Accents",
			description:
				"Focus on shifting the accent from downbeats to offbeats in a 4/4 groove.",
			link: "/",
		},
	];
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<div
			class="flex flex-col gap-5 md:flex-row md:items-start md:justify-between"
		>
			<PageHeader
				title="Exercises Database"
				description="Curate your personal technical repertoire."
			/>
			<UButton
				icon="i-lucide-plus"
				label="Add Exercise"
				size="md"
				class="w-fit rounded-xl px-4! py-2! font-semibold"
			/>
		</div>

		<div class="flex flex-col md:flex-row md:flex-wrap gap-4 lg:gap-6">
			<ExerciseCard
				v-for="exercise in exercises"
				:key="exercise.id"
				:type="exercise.type"
				:title="exercise.title"
				:description="exercise.description"
				:link="exercise.link"
			/>
		</div>
	</div>
</template>
