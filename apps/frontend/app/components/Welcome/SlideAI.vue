<script setup lang="ts">
	defineOptions({
		title: "AI ASSISTANT",
	});
</script>

<template>
	<WelcomeSlide>
		<template #left>
			<h2>Your Built-In Music Coach</h2>
			<p>
				Need inspiration or answers to complex theory? The AI Assistant
				is always ready to assist.
			</p>
			<p>
				Ask the **Teacher** agent for structured theory answers, or
				invoke the **Exercise Generator** agent to automatically draft
				new exercises matching your intent and save them directly to
				your repertoire library.
			</p>
		</template>

		<template #right>
			<div
				class="w-full max-w-87.5 scale-95 lg:scale-90 origin-center flex flex-col gap-3"
			>
				<!-- User Bubble -->
				<div
					class="self-end bg-primary/20 text-white rounded-2xl rounded-tr-sm p-3 max-w-[85%] border border-primary/20"
				>
					<p class="text-sm text-white">
						Can you recommend a finger independence drill for
						guitar?
					</p>
				</div>

				<!-- Assistant Bubble -->
				<div
					class="self-start bg-bg-secondary border border-bg-tertiary/50 text-text-secondary rounded-2xl rounded-bl-sm p-4 max-w-[85%] space-y-2"
				>
					<p class="text-sm text-text-secondary">
						Here is your custom
						<strong>Jazz Voicings</strong> exercise:
					</p>
					<p class="text-sm text-text-secondary">
						- Play major 7th and minor 7th drop-2 voicings along the
						circle of fourths.
					</p>
					<p class="text-sm text-text-secondary">
						- Focus on smooth voice leading and minimum hand
						movement.
					</p>
				</div>

				<!-- Save Button -->
				<UButton
					label="Save to Library"
					size="lg"
					color="primary"
					class="w-fit self-start mt-1 cursor-pointer"
				/>
			</div>
		</template>
	</WelcomeSlide>
</template>
