<template>
	<div class="flex min-h-screen bg-bg">
		<!-- Main content area -->
		<div class="flex-1 flex flex-col min-w-0">
			<!-- Mobile: Top header -->
			<AppMobileHeader />

			<!-- Page content -->
			<main class="flex-1 p-4 pt-24 pb-24 lg:p-0">
				<slot />
			</main>

			<!-- Mobile: Bottom nav -->
			<AppBottomNav />
		</div>
	</div>
</template>
