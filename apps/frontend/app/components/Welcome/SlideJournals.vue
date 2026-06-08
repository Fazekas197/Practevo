<script setup lang="ts">
	defineOptions({
		title: "PRACTICE JOURNALS",
	});
</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>3 Modes of Practice</h2>
			<p>
				Practevo structures your practice sessions across three distinct
				cognitive modalities. By categorizing your focus, you ensure a healthy
				balance between pure mechanics, practical application, and artistic
				expression.
			</p>
			<p>
				This division helps you avoid repetitive burnouts, tracks exactly where
				your time is spent, and encourages you to dedicate time to actual
				songwriting and improvisation alongside technical drills.
			</p>
		</template>

		<template #right>
			<div
				class="w-full max-w-85 scale-95 lg:scale-85 origin-center space-y-4"
			>
				<div
					class="p-4 rounded-xl bg-bg-secondary border border-bg-tertiary/50 space-y-2"
				>
					<span
						class="px-3 py-1 rounded-full text-sm font-bold bg-primary/10 text-primary inline-block"
					>
						Core Concepts
					</span>
					<p class="text-text-secondary text-base">
						Focus on slow, deliberate muscle memory development and
						basic technical concepts.
					</p>
				</div>
				<div
					class="p-4 rounded-xl bg-bg-secondary border border-bg-tertiary/50 space-y-2"
				>
					<span
						class="px-3 py-1 rounded-full text-sm font-bold bg-secondary/10 text-secondary inline-block"
					>
						Application
					</span>
					<p class="text-text-secondary text-base">
						Apply your technical exercises to real musical pieces,
						scales, and performance contexts.
					</p>
				</div>
				<div
					class="p-4 rounded-xl bg-bg-secondary border border-bg-tertiary/50 space-y-2"
				>
					<span
						class="px-3 py-1 rounded-full text-sm font-bold bg-tertiary/10 text-tertiary inline-block"
					>
						Creativity
					</span>
					<p class="text-text-secondary text-base">
						Express yourself through songwriting, improvisation,
						jamming, and self-exploration.
					</p>
				</div>
			</div>
		</template>
	</WelcomeSlide>
</template>
