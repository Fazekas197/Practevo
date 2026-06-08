<script setup lang="ts">
defineOptions({
	title: "STUDY PLANS",
});

</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>Goal-Oriented Timelines</h2>
			<p>
				Study Plans help you define clear, instrument-specific practice
				schedules. Set starting dates, deadlines, and objectives to keep your
				study sessions focused.
			</p>
			<p>
				Link specific study areas and goals to each plan to ensure you are
				focusing on the exact skills you need to achieve your personal
				milestones.
			</p>
		</template>

		<template #right>
			<div class="w-full max-w-[320px] scale-90 lg:scale-80 origin-center">
				<PlanCard
					title="Guitar"
					dateRange="12.03.2026 - 12.07.2026"
					:goalsCompleted="2"
					:goalsTotal="10"
					:journalsCount="5"
					to="#"
					class="w-full"
				/>
			</div>
		</template>
	</WelcomeSlide>
</template>
