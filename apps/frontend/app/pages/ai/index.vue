<script setup lang="ts">
	const profs = [
		{
			id: 1,
			name: "Cadence",
			description:
				"Your Socratic guide to deep musical understanding. I blend conservatory rigor with simple analogies...",
			link: "/",
		},
		{
			id: 2,
			name: "Meter",
			description:
				"A digital personal trainer, instantly generating customized technical drills based on your skill...",
			link: "/",
		},
	];
</script>

<template>
	<div class="lg:pr-72 xl:pr-80">
		<!-- Main content -->
		<div class="space-y-7 lg:space-y-10">
			<PageHeader
				title="AI Profs"
				description="Personalized AI assistants tailored to your instrument."
			/>

			<div class="space-y-5 lg:space-y-6">
				<div class="flex items-center gap-5">
					<h2>Choose your professor</h2>
					<!-- Mobile-only: History button → slideover trigger -->
					<USlideover
						side="right"
						class="lg:hidden"
						:overlay="false"
						title="Recent Discussions"
						:ui="{ title: 'text-white', header: 'px-8!' }"
					>
						<UButton
							icon="i-lucide-history"
							label="History"
							class="w-fit rounded-xl px-8! py-2! font-semibold"
						/>

						<template #body>
							<AIHistorySidebar />
						</template>
					</USlideover>
				</div>

				<div
					class="flex flex-col md:flex-row md:flex-wrap gap-4 lg:gap-6"
				>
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

		<!-- Desktop-only: fixed History sidebar -->
		<aside
			class="hidden lg:flex flex-col px-6 py-4 shrink-0 bg-bg-black fixed right-0 top-0 h-dvh z-10"
		>
			<AIHistorySidebar />
		</aside>
	</div>
</template>
