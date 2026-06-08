<script setup lang="ts">
	import { ref, computed } from "vue";
	import WelcomeSlideWelcome from "~/components/Welcome/SlideWelcome.vue";
	import WelcomeSlideExercises from "~/components/Welcome/SlideExercises.vue";
	import WelcomeSlidePlans from "~/components/Welcome/SlidePlans.vue";
	import WelcomeSlideJournals from "~/components/Welcome/SlideJournals.vue";
	import WelcomeSlideLogging from "~/components/Welcome/SlideLogging.vue";
	import WelcomeSlideAnalytics from "~/components/Welcome/SlideAnalytics.vue";
	import WelcomeSlideAI from "~/components/Welcome/SlideAI.vue";

	definePageMeta({
		layout: "auth",
	});

	const currentSlide = ref(1);

	const slideComponents: Record<number, any> = {
		1: WelcomeSlideWelcome,
		2: WelcomeSlideExercises,
		3: WelcomeSlidePlans,
		4: WelcomeSlideJournals,
		5: WelcomeSlideLogging,
		6: WelcomeSlideAnalytics,
		7: WelcomeSlideAI,
	};

	const totalSlides = Object.keys(slideComponents).length;

	const currentSlideComponent = computed(
		() => slideComponents[currentSlide.value],
	);
	const currentSlideTitle = computed(
		() => currentSlideComponent.value?.title || "",
	);

	function nextSlide() {
		if (currentSlide.value < totalSlides) {
			currentSlide.value++;
		} else {
			navigateTo("/");
		}
	}

	function prevSlide() {
		if (currentSlide.value > 1) {
			currentSlide.value--;
		}
	}

	useSeoMeta({
		title: "Welcome | Practevo",
		description:
			"Get started with the Practevo music practice tracker feature walkthrough.",
		robots: "noindex, nofollow",
		ogTitle: "Welcome | Practevo",
		ogDescription:
			"Get started with the Practevo music practice tracker feature walkthrough.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<WelcomeCard
		:current-slide="currentSlide"
		:total-slides="totalSlides"
		:current-slide-title="currentSlideTitle"
		@prev="prevSlide"
		@next="nextSlide"
		@skip="navigateTo('/')"
	>
		<template #left>
			<component :is="currentSlideComponent" part="left" />
		</template>
		<template #right>
			<component :is="currentSlideComponent" part="right" />
		</template>
	</WelcomeCard>
</template>
