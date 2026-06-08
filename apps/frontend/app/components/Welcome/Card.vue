<script setup lang="ts">
	import { ref, watch } from "vue";

	const props = defineProps<{
		currentSlide: number;
		totalSlides: number;
		currentSlideTitle: string;
	}>();

	defineEmits<{
		(e: "prev"): void;
		(e: "next"): void;
		(e: "skip"): void;
	}>();

	const scrollContainer = ref<HTMLDivElement | null>(null);

	watch(
		() => props.currentSlide,
		() => {
			if (scrollContainer.value) {
				scrollContainer.value.scrollTop = 0;
			}
		},
	);
</script>

<template>
	<div class="relative w-full max-w-4xl px-4">
		<!-- Skip link positioned top-right above the card -->
		<div class="absolute -top-8 right-4 z-10">
			<UButton
				variant="ghost"
				class="text-text-grey hover:text-text cursor-pointer transition-colors p-0! font-normal border-none"
				@click="$emit('skip')"
			>
				Skip Walkthrough
			</UButton>
		</div>

		<!-- Main Card -->
		<div
			class="w-full h-[70dvh] lg:h-auto bg-bg-secondary border border-bg-tertiary/50 relative overflow-hidden flex flex-col rounded-2xl shadow-xl"
		>
			<!-- Progress Bar inside the card top -->
			<div class="absolute top-0 left-0 w-full h-1 bg-bg-tertiary z-20">
				<div
					class="h-full bg-primary transition-all duration-300 ease-out"
					:style="{ width: `${(currentSlide / totalSlides) * 100}%` }"
				></div>
			</div>

			<!-- Content Area with Transition -->
			<div
				ref="scrollContainer"
				class="flex-1 min-h-0 lg:min-h-115 flex flex-col justify-stretch overflow-y-auto"
			>
				<Transition name="fade" mode="out-in">
					<div
						:key="currentSlide"
						class="grid grid-cols-1 lg:grid-cols-2 items-stretch flex-1 min-h-95 lg:min-h-115"
					>
						<!-- Left Column (Text & Header) -->
						<div
							class="p-5 lg:p-10 flex flex-col justify-center bg-bg-secondary space-y-3 lg:space-y-6"
						>
							<p
								class="text-secondary text-xs font-bold uppercase tracking-widest"
							>
								{{ currentSlide }} / {{ totalSlides }} •
								{{ currentSlideTitle }}
							</p>

							<div class="space-y-3 lg:space-y-6">
								<slot name="left" />
							</div>
						</div>

						<!-- Right Column (Mockups) -->
						<div
							class="p-5 lg:p-10 flex justify-center items-center bg-bg border-t lg:border-t-0 lg:border-l border-bg-tertiary/50"
						>
							<slot name="right" />
						</div>
					</div>
				</Transition>
			</div>

			<!-- Slide Footer Navigation -->
			<div
				class="p-3 lg:py-3.5 lg:px-10 flex items-center justify-between border-t border-bg-tertiary/50 gap-4 bg-bg-secondary z-10"
			>
				<UButton
					variant="soft"
					size="md"
					class="w-32 hover:bg-bg-tertiary transition-colors"
					:disabled="currentSlide === 1"
					@click="$emit('prev')"
				>
					Previous
				</UButton>

				<UButton
					color="primary"
					size="md"
					class="w-32 font-bold cursor-pointer"
					@click="$emit('next')"
				>
					{{
						currentSlide === totalSlides
							? "Get Started"
							: "Continue"
					}}
				</UButton>
			</div>
		</div>
	</div>
</template>

<style scoped>
	.fade-enter-active,
	.fade-leave-active {
		transition: opacity 0.15s ease;
	}
	.fade-enter-from,
	.fade-leave-to {
		opacity: 0;
	}
</style>
