<script setup lang="ts">
defineOptions({
	title: "WELCOME",
});

</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>Your Journey to Music Mastery</h2>
			<p>
				Practevo is built around a three-pillar system designed to streamline
				your music practice. By organizing your learning into a structured
				workflow, you build long-term muscle memory and deep theoretical
				understanding.
			</p>
			<p>
				Curate your <strong>Exercise Database</strong>, organize them into
				goal-oriented <strong>Study Plans</strong>, and log details of your
				practice in <strong>Practice Journals</strong>.
			</p>
		</template>

		<template #right>
			<div
				class="w-full max-w-[320px] scale-90 lg:scale-80 origin-center space-y-4"
			>
				<p
					class="text-text-grey text-xs font-bold uppercase tracking-wider"
				>
					Active Study Plans
				</p>
				<PlanCard
					title="Guitar"
					dateRange="12.03.2026 - 12.07.2026"
					:goalsCompleted="2"
					:goalsTotal="10"
					:journalsCount="5"
					to="#"
					class="w-full"
				/>

				<p
					class="text-text-grey text-xs font-bold uppercase tracking-wider pt-2"
				>
					Recent Sessions
				</p>
				<SessionCard
					created_at="08.06.2026"
					title="Core Concepts"
					instrument="Guitar"
					:total_time="45"
					to="#"
					class="w-full max-w-none lg:max-w-none"
				/>
			</div>
		</template>
	</WelcomeSlide>
</template>
