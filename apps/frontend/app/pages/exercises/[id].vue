<script setup lang="ts">
	const exercise = {
		name: "Two on Two off",
		instrument: "bass",
		concept: "rhythm",
		description:
			'The "Two on Two off" technique is designed to internalize the pulse by alternating between audible execution and silent internal subdivision. It challenges your rhythmic stability by removing the external anchor of the metronome or sound for equal intervals.',
		steps: [
			{
				text: "Set your metronome to a comfortable tempo (start at 80 BPM).",
				subSteps: [
					"Choose a simple scale or single-note rhythmic pattern.",
				],
			},
			{
				text: 'Play the pattern for two full measures (the "On" phase).',
				subSteps: [
					"Ensure every note is perfectly locked to the beat.",
					"Ensure every note is perfectly locked to the beat.",
				],
			},
			{
				text: 'Stop playing for the following two measures (the "Off" phase), but continue to subdivide the rhythm in your head or by tapping your foot silently.',
			},
			{
				text: "Re-enter exactly on the first beat of the third measure.",
				subSteps: [
					"If your entry is shaky, your internal clock is drifting.",
				],
			},
		],
		creationDate: "10.02.2026",
		tips: [
			"Keep your wrists relaxed during the transition to triplets to avoid 'rushing' the pulse.",
			"Exaggerate the accents on the downbeats of each measure to ground the rhythm.",
			"Record yourself and listen back at 50% speed to hear micro-timing errors.",
		],
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-4xl">
		<!-- Header Section -->
		<div class="space-y-1 lg:space-y-3">
			<h1>{{ exercise.name }}</h1>
			<div class="flex items-center gap-3 lg:gap-4">
				<Label :type="exercise.instrument" />
				<Label :type="exercise.concept" />
				<p class="text-sm lg:text-base text-text-grey">
					Created at {{ exercise.creationDate }}
				</p>
			</div>
		</div>

		<!-- Description Blockquote -->
		<div class="pl-4 border-l-4 border-secondary py-1">
			<p class="italic">
				{{ exercise.description }}
			</p>
		</div>

		<!-- How to do it Section -->
		<div class="space-y-3">
			<h2>How to do it</h2>

			<ol
				class="list-decimal pl-5 space-y-3 marker:text-secondary text-text-secondary"
			>
				<li
					class="pl-2"
					v-for="(step, index) in exercise.steps"
					:key="index"
				>
					<p>{{ step.text }}</p>

					<ul
						v-if="step.subSteps?.length"
						class="list-[circle] pl-5 marker:text-text-grey text-text-grey"
					>
						<li
							class="pl-1"
							v-for="(subStep, subIndex) in step.subSteps"
							:key="subIndex"
						>
							<p>{{ subStep }}</p>
						</li>
					</ul>
				</li>
			</ol>
		</div>

		<!-- Tips Section -->
		<div class="space-y-3">
			<div class="flex items-center gap-3">
				<div class="flex justify-center w-6 lg:w-7 shrink-0">
					<UIcon
						name="i-lucide-lightbulb"
						class="size-6 lg:size-7 text-[#FF9E5E]"
					/>
				</div>
				<h2>Tips</h2>
			</div>

			<ul class="space-y-3">
				<li
					class="flex items-center gap-2"
					v-for="(tip, index) in exercise.tips"
					:key="index"
				>
					<div class="flex justify-center w-6 lg:w-7 shrink-0">
						<UIcon
							name="i-lucide:circle-check"
							class="size-4 lg:size-5 text-secondary"
						/>
					</div>
					<p>
						{{ tip }}
					</p>
				</li>
			</ul>
		</div>
	</div>
</template>
