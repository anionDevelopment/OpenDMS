import { defineConfig } from 'vitest/config';

/*
 * The angular unit-test-builder does not offer an option for the output-folder of the coverage-report, so the
 * only way to write it to the artifacts-folder of the codeunit is this file. The build-pipeline expects the
 * cobertura-file at "Other/Artifacts/TestCoverage", like for every other codeunit.
 *
 * The provider has to be istanbul and not v8: istanbul writes the cobertura-file with the same library
 * ("istanbul-reports") which karma-coverage used before, so the structure of the file stays the one the
 * build-pipeline reads.
 *
 * The amount of workers is limited, because vitest starts one process per test-file and by default as many of
 * them at once as the machine has processors. In the container of the build-pipeline every one of them loads its
 * modules from the same slow file-system, so they slow each other down until one of them does not answer within
 * the fixed time-limit of vitest ("Timeout waiting for worker to respond"), which fails the run although every
 * testcase passed.
 */
export default defineConfig({
  test: {
    maxWorkers: 4,
    coverage: {
      provider: 'istanbul',
      reportsDirectory: 'Other/Artifacts/TestCoverage',
    },
  },
});
