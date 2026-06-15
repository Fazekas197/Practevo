<template>
	<UDashboardGroup class="flex h-dvh bg-bg">
		<!-- Desktop: Sidebar -->
		<AppSidebar />

		<!-- Main content area -->
		<UDashboardPanel
			class="flex-1 flex flex-col min-w-0 h-dvh overflow-y-auto"
		>
			<!-- Mobile: Top header -->
			<AppMobileHeader />

			<!-- Page content -->
			<main class="flex-1 p-4 pt-20 pb-26 lg:p-12 xl:max-w-7xl">
				<motion.div
					:initial="
						isFirstLoad
							? { opacity: 0, y: 20 }
							: { opacity: 1, y: 0 }
					"
					:animate="{ opacity: 1, y: 0 }"
					:transition="{ duration: 0.4 }"
					class="flex items-center gap-4 pb-3"
				>
					<button
						type="button"
						@click="goBack"
						:disabled="!hasBack"
						class="inline-flex items-center gap-1.5 text-xs lg:text-sm font-normal text-text-grey active:text-text-grey/30 hover:text-text-grey/50 disabled:opacity-30 disabled:cursor-default cursor-pointer border-none p-0 w-fit transition-colors"
					>
						<UIcon name="i-lucide-arrow-left" class="size-4" />
						<span>Back</span>
					</button>

					<button
						type="button"
						@click="goForward"
						:disabled="!hasForward"
						class="inline-flex items-center gap-1.5 text-xs lg:text-sm font-normal text-text-grey active:text-text-grey/30 hover:text-text-grey/50 disabled:opacity-30 disabled:cursor-default cursor-pointer border-none p-0 w-fit transition-colors"
					>
						<span>Forward</span>
						<UIcon name="i-lucide-arrow-right" class="size-4" />
					</button>
				</motion.div>

				<slot />
			</main>

			<!-- Mobile: Bottom nav -->
			<AppBottomNav />
		</UDashboardPanel>
	</UDashboardGroup>
</template>

<script lang="ts" setup>
	import { motion } from "motion-v";

	const router = useRouter();
	const route = useRoute();
	const hasBack = ref(false);
	const hasForward = ref(false);
	const isFirstLoad = useState("isFirstLoad", () => true);

	const updateHistoryState = () => {
		if (typeof window !== "undefined") {
			hasBack.value = !!(
				window.history.state && window.history.state.back
			);
			hasForward.value = !!(
				window.history.state && window.history.state.forward
			);
		}
	};

	onMounted(() => {
		updateHistoryState();
		if (isFirstLoad.value) {
			isFirstLoad.value = false;
		}
	});

	watch(() => route.fullPath, updateHistoryState);

	function goBack() {
		if (window.history.state && window.history.state.back) {
			router.back();
		}
	}

	function goForward() {
		if (window.history.state && window.history.state.forward) {
			router.forward();
		}
	}
</script>
