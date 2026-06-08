<script setup lang="ts">
defineOptions({
	title: "LOGGING",
});

</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>Track Every Metric</h2>
			<p>
				Each practice entry in a journal lets you log specific stats for every
				exercise. Keep record of exercise duration in minutes and track your
				current speed in beats per minute (BPM).
			</p>
			<p>
				Add qualitative notes at the end of the session to record physical
				sensations, stiff transitions, or areas to focus on next time.
			</p>
		</template>

		<template #right>
			<div class="w-full max-w-[320px] scale-90 lg:scale-80 origin-center">
				<ExerciseJournalCard
					type="Theory"
					title="Circle of Fifths Arpeggios"
					:duration="10"
					:bpm="112"
					description="This arpeggio exercise focuses on harmonic transitions around the circle of fifths to build voice-leading muscle memory."
					notes='"Focus on the transition between G7 and Cmaj7."'
					:to="null"
					readonly
				/>
			</div>
		</template>
	</WelcomeSlide>
</template>
