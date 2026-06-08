<script setup lang="ts">
defineOptions({
	title: "ANALYTICS",
});

</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>Post-Plan Intelligence</h2>
			<p>
				Completing a study plan generates a comprehensive analytics report
				detailing your efforts.
			</p>
			<p>
				Review your total practice hours, total session counts, average
				session durations, and goal success ratios. Visualize your progress
				with charts detailing time spent by study area, journal mode, and
				weekly trends.
			</p>
		</template>

		<template #right>
			<div
				class="w-full max-w-90 scale-95 lg:scale-90 origin-center space-y-4"
			>
				<!-- Stat Cards Grid -->
				<div class="grid grid-cols-2 gap-3">
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 space-y-1"
					>
						<p
							class="text-[10px] font-bold text-text-grey uppercase tracking-wider"
						>
							Total Time
						</p>
						<p class="text-base font-bold text-text">45 min</p>
					</div>
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 space-y-1"
					>
						<p
							class="text-[10px] font-bold text-text-grey uppercase tracking-wider"
						>
							Sessions
						</p>
						<p class="text-base font-bold text-text">3</p>
					</div>
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 space-y-1"
					>
						<p
							class="text-[10px] font-bold text-text-grey uppercase tracking-wider"
						>
							Avg Duration
						</p>
						<p class="text-base font-bold text-text">15 min</p>
					</div>
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 space-y-1"
					>
						<p
							class="text-[10px] font-bold text-text-grey uppercase tracking-wider"
						>
							Goals
						</p>
						<p class="text-base font-bold text-text">2 / 5</p>
					</div>
				</div>

				<!-- Visual Dummy Charts -->
				<div class="grid grid-cols-3 gap-3">
					<!-- Chart 1: Study Areas Horizontal Bars -->
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 space-y-2 flex flex-col justify-between min-h-35"
					>
						<p
							class="text-[9px] font-bold text-text-grey uppercase tracking-wider leading-tight"
						>
							Study Areas
						</p>
						<div class="space-y-2 flex-1 flex flex-col justify-center">
							<div class="space-y-0.5">
								<div class="flex justify-between text-[8px] text-text-grey">
									<span>Tech</span>
									<span>75%</span>
								</div>
								<div
									class="h-1.5 w-full bg-bg-tertiary rounded-full overflow-hidden"
								>
									<div
										class="h-full bg-primary rounded-full"
										style="width: 75%"
									></div>
								</div>
							</div>
							<div class="space-y-0.5">
								<div class="flex justify-between text-[8px] text-text-grey">
									<span>Rhy</span>
									<span>50%</span>
								</div>
								<div
									class="h-1.5 w-full bg-bg-tertiary rounded-full overflow-hidden"
								>
									<div
										class="h-full bg-secondary rounded-full"
										style="width: 50%"
									></div>
								</div>
							</div>
						</div>
					</div>

					<!-- Chart 2: SVG Donut Chart -->
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 flex flex-col items-center justify-between min-h-35"
					>
						<p
							class="text-[9px] font-bold text-text-grey uppercase tracking-wider leading-tight self-start"
						>
							Modes
						</p>
						<div class="relative flex items-center justify-center my-auto">
							<svg class="size-16" viewBox="0 0 36 36">
								<circle
									cx="18"
									cy="18"
									r="15.915"
									fill="transparent"
									stroke="#2a2a2a"
									stroke-width="4.2"
								></circle>
								<!-- Core Concepts (45%) -->
								<circle
									cx="18"
									cy="18"
									r="15.915"
									fill="transparent"
									stroke="#7c3aed"
									stroke-width="4.2"
									stroke-dasharray="45 55"
									stroke-dashoffset="25"
								></circle>
								<!-- Application (35%) -->
								<circle
									cx="18"
									cy="18"
									r="15.915"
									fill="transparent"
									stroke="#c0c1ff"
									stroke-width="4.2"
									stroke-dasharray="35 65"
									stroke-dashoffset="80"
								></circle>
								<!-- Creativity (20%) -->
								<circle
									cx="18"
									cy="18"
									r="15.915"
									fill="transparent"
									stroke="#ffb783"
									stroke-width="4.2"
									stroke-dasharray="20 80"
									stroke-dashoffset="115"
								></circle>
							</svg>
						</div>
					</div>

					<!-- Chart 3: Weekly Practice Vertical Bars -->
					<div
						class="p-3 bg-bg-secondary rounded-xl border border-bg-tertiary/50 space-y-2 flex flex-col justify-between min-h-35"
					>
						<p
							class="text-[9px] font-bold text-text-grey uppercase tracking-wider leading-tight"
						>
							Weekly Trend
						</p>
						<div class="flex items-end justify-between h-14 pt-2">
							<div class="h-5 w-2 bg-secondary/80 rounded-t-sm"></div>
							<div class="h-10 w-2 bg-secondary/80 rounded-t-sm"></div>
							<div class="h-7 w-2 bg-secondary/80 rounded-t-sm"></div>
							<div class="h-12 w-2 bg-primary rounded-t-sm"></div>
							<div class="h-9 w-2 bg-secondary/80 rounded-t-sm"></div>
						</div>
					</div>
				</div>
			</div>
		</template>
	</WelcomeSlide>
</template>
