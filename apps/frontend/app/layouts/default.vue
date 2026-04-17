<template>
	<UDashboardGroup class="flex h-screen bg-bg">
		<!-- Desktop: Sidebar -->
		<AppSidebar />

		<!-- Main content area -->
		<UDashboardPanel
			class="flex-1 flex flex-col min-w-0 h-screen overflow-y-auto"
		>
			<!-- Mobile: Top header -->
			<AppMobileHeader />

			<!-- Page content -->
			<main class="flex-1 p-4 pt-24 pb-28 lg:p-8 lg:pt-8 lg:pb-8">
				<slot />
			</main>

			<!-- Mobile: Bottom nav -->
			<AppBottomNav />
		</UDashboardPanel>
	</UDashboardGroup>
</template>
