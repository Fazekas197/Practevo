// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
	compatibilityDate: "2025-07-15",
	future: {
		compatibilityVersion: 4,
	},
	srcDir: "app",
	devtools: { enabled: true },
	modules: ["@nuxt/ui", "@pinia/nuxt", "@nuxtjs/supabase"],
	supabase: {
		redirectOptions: {
			login: "/auth", // Send unauthenticated users here
			callback: "/auth/confirm", // Supabase OAuth callback route
			exclude: ["/auth", "/auth/*"], // DO NOT redirect if they are already on the auth pages!
		},
	},
	runtimeConfig: {
		public: {
			apiBase:
				process.env.NUXT_PUBLIC_API_BASE ||
				"http://localhost:5076/api/v1",
		},
	},
	css: ["~/assets/css/main.css"],
	ui: {
		colorMode: false,
	},
	build: {
		transpile: ["@internationalized/date"],
	},
	alias: {
		cookie: "cookie-es",
	},
	nitro: {
		alias: {
			cookie: "cookie-es",
		},
		externals: {
			inline: [
				"vue",
				"vue-router",
				"@vue/runtime-core",
				"@vue/reactivity",
				"@vue/shared",
				"pinia",
			],
		},
	},
	vite: {
		optimizeDeps: {
			include: ["vue", "vue-router", "pinia"],
		},
		ssr: {
			noExternal: [
				"vue",
				"vue-router",
				"@vue/runtime-core",
				"@vue/reactivity",
				"@vue/shared",
				"pinia",
			],
		},
	},
});
