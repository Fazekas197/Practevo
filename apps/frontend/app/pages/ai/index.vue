<script setup lang="ts">
	const profs = [
		{
			id: 1,
			name: "Prof Cadence",
			description:
				"Your Socratic guide to deep musical understanding. I blend conservatory rigor with simple analogies...",
			link: "/",
		},
		{
			id: 2,
			name: "Prof Meter",
			description:
				"A digital personal trainer, instantly generating customized technical drills based on your skill...",
			link: "/",
		},
	];
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<PageHeader
			title="AI Profs"
			description="Personalized AI assistants tailored to your instrument."
		/>

		<div class="space-y-5 lg:space-y-6">
			<div class="flex flex-row items-center gap-5 justify-between">
				<h2>Choose your professor</h2>
				<UButton
					icon="i-lucide-history"
					label="History"
					class="w-fit rounded-xl px-4 py-2 font-semibold"
				/>
			</div>

			<div class="flex flex-col md:flex-row md:flex-wrap gap-4 lg:gap-6">
				<AIProfCard
					v-for="prof in profs"
					:key="prof.id"
					:name="prof.name"
					:description="prof.description"
					:link="prof.link"
				/>
			</div>
		</div>
	</div>
</template>
