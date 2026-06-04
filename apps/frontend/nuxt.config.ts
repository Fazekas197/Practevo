import { fileURLToPath } from "node:url";

export default defineNuxtConfig({
	compatibilityDate: "2025-07-15",
	future: {
		compatibilityVersion: 4,
	},
	srcDir: "app",
	devtools: { enabled: false },
	app: {
		head: {
			link: [
				{ rel: "icon", type: "image/svg+xml", href: "/favicon.svg" },
				{ rel: "icon", type: "image/x-icon", href: "/favicon.ico" },
				{
					rel: "icon",
					type: "image/png",
					sizes: "32x32",
					href: "/favicon-32x32.png",
				},
				{
					rel: "icon",
					type: "image/png",
					sizes: "16x16",
					href: "/favicon-16x16.png",
				},
				{
					rel: "apple-touch-icon",
					sizes: "180x180",
					href: "/apple-touch-icon.png",
				},
			],
		},
	},
	modules: [
		"@comark/nuxt",
		"@nuxt/ui",
		"@pinia/nuxt",
		"@nuxtjs/supabase",
		"nuxt-echarts",
	],
	echarts: {
		charts: ["BarChart", "PieChart"],
		components: ["TooltipComponent", "GridComponent", "LegendComponent"],
		renderer: "canvas",
	},
	supabase: {
		redirectOptions: {
			login: "/auth",
			callback: "/auth/confirm",
			exclude: ["/auth", "/auth/*"],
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
