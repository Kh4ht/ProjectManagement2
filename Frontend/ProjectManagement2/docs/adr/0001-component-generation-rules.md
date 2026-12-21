# 0001. Component Generation Rules

**Status:** Accepted (2026-12-20)

## Context

We want to standardize how Angular artifacts (components, directives, services) are generated across the project:

- Skip generating unnecessary test files
- Include the type name in the class name

## Decision

### 1. Terminal

When generating a new Angular artifact from the terminal, use the corresponding command:

**Component**

```bash
ng g c componentName --skip-tests --type=component --add-type-to-class-name
```

**Directive**

```bash
ng g d directiveName --skip-tests --type=directive --add-type-to-class-name
```

**Service**

```bash
ng g s serviceName --skip-tests --type=service --add-type-to-class-name
```

### 2. Angular Schematics Extension

If you are using the [Angular Schematics](https://marketplace.visualstudio.com/items?itemName=cyrilletuzi.angular-schematics) extension by Cyrille Tuzi, add the following to the root of `angular.json` (or just edit them if they already exist):

```json
{
  "schematics": {
    "@schematics/angular:component": {
      "skipTests": true,
      "type": "component",
      "addTypeToClassName": true
    },
    "@schematics/angular:directive": {
      "skipTests": true,
      "type": "directive",
      "addTypeToClassName": true
    },
    "@schematics/angular:service": {
      "skipTests": true,
      "type": "service",
      "addTypeToClassName": true
    }
  }
}
```

## Reason

When a component and a service share the same name, it becomes harder to tell whether an import refers to a service or a component. Including the type name in the class name makes them clearly distinguishable at a glance.
