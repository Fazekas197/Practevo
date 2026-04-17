<template>
	<div class="space-y-7 lg:space-y-10">
		<PageHeader />

		<div class="flex flex-col xl:flex-row gap-3 xl:gap-12 w-full">
			<!-- Active Study Plans -->
			<div class="lg:w-fit min-w-0 space-y-3 lg:space-y-5">
				<div class="flex items-center justify-between">
					<h2>Active Study Plans</h2>
					<NuxtLink
						to="/plans"
						class="text-sm font-semibold text-text-grey hover:text-text transition-colors"
					>
						View all
					</NuxtLink>
				</div>

				<div
					class="flex overflow-x-auto snap-x snap-mandatory gap-4 pb-4 lg:gap-6"
				>
					<PlanCard
						class="snap-start shrink-0"
						icon="i-lucide-music"
						title="Guitar Plan"
						dateRange="12.03.2026 - 12.07.2026"
						:goalsCompleted="0"
						:goalsTotal="10"
						:journalsCount="10"
					/>
					<PlanCard
						class="snap-start shrink-0"
						icon="i-lucide-piano"
						title="Piano Plan"
						dateRange="12.03.2026 - 12.07.2026"
						:goalsCompleted="4"
						:goalsTotal="12"
						:journalsCount="24"
					/>
				</div>
			</div>

			<!-- Recent Sessions -->
			<div class="flex-1 w-full xl:w-fit shrink-0 space-y-3 lg:space-y-5">
				<h2>Recent Sessions</h2>

				<div class="flex flex-col gap-4">
					<SessionCard
						month="OCT"
						:day="24"
						title="Core Concepts"
						instrument="Guitar"
						time="45m"
					/>
					<SessionCard
						month="OCT"
						:day="22"
						title="Applications"
						instrument="Piano"
						time="120m"
					/>
					<SessionCard
						month="OCT"
						:day="21"
						title="Creativity"
						instrument="Guitar"
						time="30m"
					/>
				</div>
			</div>
		</div>
	</div>
</template>
