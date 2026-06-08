<script setup lang="ts">
defineOptions({
	title: "EXERCISE DATABASE",
});

</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>Your Technical Repertoire</h2>
			<p>
				Exercises are the building blocks of your technical growth. Design
				detailed drills mapped to specific Study Areas like Technique, Rhythm,
				or Theory.
			</p>
			<p>
				Add steps, sub-steps, tempo targets, and performance tips so that when
				you sit down to practice, you know exactly what to play and how to
				execute it perfectly.
			</p>
		</template>

		<template #right>
			<div class="w-full max-w-[320px] scale-90 lg:scale-80 origin-center">
				<ExerciseCard
					type="Rhythm"
					title="Chromatic Speed Burst"
					description="Short, high-intensity finger movement drills for muscle memory development, hand coordination, and pick speed."
					to="#"
					class="w-full max-w-none lg:max-w-none"
				/>
			</div>
		</template>
	</WelcomeSlide>
</template>
