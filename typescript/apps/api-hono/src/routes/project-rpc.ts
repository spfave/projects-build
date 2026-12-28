import { hc } from "hono/client";
// import { HTTPException } from "hono/http-exception";
import { validator } from "hono/validator";

import {
	type Project,
	transformProject,
	validateProject,
	validateProjectId,
} from "@projectsbuild/core/project";
import * as db from "@projectsbuild/db-drizzle/stores/project.ts";
import { HttpStatus } from "@projectsbuild/library/constants";
import { jSend } from "@projectsbuild/library/utils";
import { defaultRouter } from "#lib/init.ts";

type RecordForm = Record<string, FormDataEntryValue>;

// Validators
const validateParamProjectId = validator("param", (params, ctx) => {
	const { id } = params;
	if (!validateProjectId(id).success)
		return ctx.json(
			jSend({ status: "fail", message: "invalid project id" }),
			HttpStatus.UNPROCESSABLE_ENTITY.code
		);

	return { id: String(id) }; // validation ensures id is string with value
	// return { id } as { id: string };
});

const validateJsonProject = validator("json", async (_json, ctx) => {
	// Note:	_json function parameter value not coming through with client fetch
	// 		without type definition type is `unknown`, can cause issues when passed as input
	const json = await ctx.req.json<RecordForm>();
	// console.info(`_json: `, _json); // LOG
	// console.info(`json: `, json); // LOG
	const validation = validateProject(json);
	if (!validation.success)
		return ctx.json(
			jSend({
				status: "fail",
				message: "invalid project",
				data: { errors: validation.errors },
			}),
			HttpStatus.UNPROCESSABLE_ENTITY.code
		);

	const validProject = transformProject(json as Project);
	return validProject;
});

// API endpoints
export type ProjectRouter = typeof projectRouter;
export const projectRouter = defaultRouter()
	.basePath("/v1/projects")

	// Note: Chain route handlers to capture types for RPC client
	// Alternate option: import app and add routes directly
	// export const projectsRouter = app.basePath("/v1/projects")
	// 	.get("/", (ctx) => {
	//	 	const projects = selectProjects();
	//	 	return ctx.json(projects, 200);
	//	 });

	// Responses:
	// 200 ok
	// 500 internal server error: exception (unknown error, db error)
	.get("/", async (ctx) => {
		// throw new Error("api - get projects", { cause: "api cause content" });
		// throw new HTTPException(HttpStatus.NOT_IMPLEMENTED.code, {
		// 	message: "http exception - api get projects",
		// 	cause: "api http exception demo",
		// });

		const projects = await db.selectProjectsQuery();
		// const projects = await db.selectProjectsSelect();
		return ctx.json(projects, HttpStatus.OK.code);
		// return ctx.json(jSend({ status: "success", data: { projects } }), HttpStatus.OK.code);
	})

	// Responses:
	// 200 ok
	// 422 unprocessable entity: validation error (invalid id)
	// 404 not found
	// 500 internal server error: exception (unknown error, db error)
	.get("/:id", validateParamProjectId, async (ctx) => {
		// throw new Error("api - get project by Id failed", { cause: "api cause" });
		const { id } = ctx.req.valid("param");

		// const project = await db.selectProjectByIdQuery(id);
		const [project] = await db.selectProjectByIdSelect(id);

		if (!project)
			return ctx.json(
				jSend({ status: "fail", message: "project not found" }),
				HttpStatus.NOT_FOUND.code
			);

		return ctx.json(project, HttpStatus.OK.code);
		// return ctx.json(jSend({ status: "success", data: { project } }), HttpStatus.OK.code);
	})

	// Responses:
	// 201 created
	// 422 unprocessable entity: validation error
	// 500 internal server error: exception (unknown error, db error)
	.post("/", validateJsonProject, async (ctx) => {
		const payload = ctx.req.valid("json");
		const [project] = await db.insertProject(payload);

		// Note: Included for return type inference, validator should ensure this doesn't occur
		if (!project)
			return ctx.json(
				jSend({ status: "error", message: HttpStatus.INTERNAL_SERVER_ERROR.phrase }),
				HttpStatus.INTERNAL_SERVER_ERROR.code
			);

		return ctx.json(project, HttpStatus.CREATED.code);
	})

	// Note: for demo only, lacks input validation to test DB constraints (DB error, internal server error)
	.post("/error", async (ctx) => {
		console.warn(`PROJECTS POST ERROR`); // LOG_WARN
		const payload = await ctx.req.json<Project>();
		console.info(`payload: `, payload); // LOG
		const [project] = await db.insertProject(payload); // will error for an invalid project input payload

		return ctx.json(project, HttpStatus.CREATED.code);
	})

	// Responses:
	// 200 ok
	// 422 unprocessable entity: validation error (invalid id, invalid project)
	// 404 not found
	// 500 internal server error: exception (unknown error, db error)
	.put("/:id", validateParamProjectId, validateJsonProject, async (ctx) => {
		const { id } = ctx.req.valid("param");
		const payload = ctx.req.valid("json");
		const [project] = await db.updateProject(id, payload);

		if (!project)
			return ctx.json(
				jSend({ status: "fail", message: "project not found" }),
				HttpStatus.NOT_FOUND.code
			);

		return ctx.json(project, HttpStatus.OK.code);
	})

	// Responses:
	// 200 ok
	// 422 unprocessable entity: validation error (invalid id)
	// 404 not found
	// 500 internal server error: exception (unknown error, db error)
	.delete("/:id", validateParamProjectId, async (ctx) => {
		const { id } = ctx.req.valid("param");
		const [project] = await db.deleteProjectReturning(id);

		if (!project)
			return ctx.json(
				jSend({ status: "fail", message: "project not found" }),
				HttpStatus.NOT_FOUND.code
			);

		return ctx.json(project, HttpStatus.OK.code);
	});

// Compiled RPC client with types
type ProjectClient = ReturnType<typeof hc<ProjectRouter>>;
export function hcProjectClientTyped(...args: Parameters<typeof hc>): ProjectClient {
	return hc<ProjectRouter>(...args);
}
