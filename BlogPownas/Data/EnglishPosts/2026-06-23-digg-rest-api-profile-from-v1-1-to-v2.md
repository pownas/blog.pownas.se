---
title: What's new in DIGG's national REST API profile? From v1.1.0 to v2.0.0
date: '2026-06-23T18:10:00+02:00'
translationId: 2026-06-23-digg-rest-api-profil-fran-v1-1-till-v2
tags: ["webbutveckling", "wcag", "css", "programmering"]
---

If you've designed and built APIs for the public sector in recent years, chances are you've used DIGG's (the Agency for Digital Government) national REST API profile, most likely version 1.1.0. The profile has always aimed to standardize and create interoperability between public sector organizations.

Recently, **version 2.0.0 of the REST API profile** was launched. If you haven't had time to pore over the updated documentation yet, this blog post is for you. We'll go through the biggest changes, what you should read up on in particular, and the relevant standards and RFCs that govern the architecture.

<!--more-->
---

## The big news: Traceability and correlation

Version 1.1.0 focused heavily on the fundamentals: naming, versioning, error handling (Problem Details), and pagination. By far the biggest news in version 2.0.0 is its formalized focus on **traceability and correlation**.

As system landscapes become increasingly distributed (microservices) and data is shared in ever-longer chains across agency boundaries, it is no longer enough to log errors locally in a system. You need to be able to trace a specific flow (a "trace") from the calling client, through the API gateway, and further down through the underlying microservices and databases.

### W3C Trace Context

To achieve distributed traceability, profile 2.0.0 points to the use of standardized HTTP headers to pass on ("propagate") tracing information. The standard that is now the de facto choice for this is **W3C Trace Context**.

The W3C standard mainly defines two HTTP headers:

1. `traceparent`: The most important header. It contains a trace ID (Trace ID), a parent ID (Parent Span ID), and flags that indicate whether the request should be logged (sampled) or not.
* *Example:* `traceparent: 00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01`


2. `tracestate`: Allows system- or vendor-specific tracing data to be included without corrupting the universal `traceparent` header.

**What this means for you:** When your API (API A) makes an outbound call to another service (API B), a strong recommendation now is that your API "picks up" the incoming `traceparent` and passes it on in the call to API B.

### OpenTelemetry – Your best friend for implementation

To avoid writing your own code to piece together W3C headers, you should take a closer look at **OpenTelemetry (OTel)**.

OpenTelemetry is an open industry standard (backed by CNCF) for how we instrument applications and generate and export telemetry data (Traces, Metrics, and Logs). OTel uses *W3C Trace Context* as its default format. By including the OpenTelemetry SDK in your technology stack (whether it's .NET, Java Spring Boot, or Node.js), propagation of `traceparent` headers between your services will happen more or less automatically.

## Upgraded tools: REST API Profile Lint Processor (RAP-LP) v2.0.0

Alongside the conceptual profile version 2.0.0, Digg also launched [**version 2.0.0 of the REST API Profile Lint Processor**](https://raplp.digg.se/). This is the open-source tool used to validate whether your OpenAPI specification (.yaml or .json) actually complies with the national profile.

New features in the tool that make your day easier:

* **API mode & web interface:** Previously, the linter tool was available only in the command prompt (CLI). The new version is supplemented with a web framework and a REST-based interface. This makes it much easier to build validation directly into your CI/CD pipelines (e.g. GitHub Actions or Azure DevOps).
* **DIGG's new central web service:** If your organization doesn't want to or can't operate the Lint Processor locally in your own environment, Digg now provides an open web service where you can test and validate your specifications online.

## Principles and RFCs that remain – don't forget the fundamentals!

Although traceability is the shiny new feature, version 2.0.0 proudly builds on the robust foundations of 1.1.0. You still need to keep a close eye on the following IETF standards (RFCs):

* **Standardized error handling (RFC 9457 / RFC 7807):** The "Problem Details for HTTP APIs" specification still applies. If your API returns an error (4xx or 5xx), it *must* respond with the Content-Type `application/problem+json` and a structured payload explaining the error. *(Note that RFC 7807 has now been superseded and technically updated by RFC 9457.)*
* **HTTP Semantics (RFC 9110):** Using the right HTTP method (GET, POST, PUT, PATCH, DELETE) in the right place and strictly correct use of HTTP status codes remain essential.
* **Security (OAuth 2.0 / OpenID Connect - RFC 6749 etc.):** The profile continues to require modern, proven token-based authentication and authorization.

## Naming conventions and plurals – what's the rule?

When discussing updates to API profiles, it's easy to get caught up in major technical news such as distributed traceability (Trace Context), but we mustn't forget the cornerstones of good API design: **URL format and resource naming**.

One of the most common questions about REST design is: *"Should the resource be called `/anstalld` or `/anstallda`?"*

Digg's national REST API profile adheres to established "best practice" for RESTful design. The same golden rules for naming still apply:

1. **Nouns, not verbs:** Resources should be named as nouns. The URL describes *what* you interact with, while the HTTP method (GET, POST, DELETE) describes the *action*.
* **Wrong:** `/get-anstallda`


2. **Always plural:** Resources should *always* be named in the plural, even when the query or call is expected to return exactly one (or zero) results. A resource represents a collection.
* **Right:** `/organisationer/5560125790`
* **Wrong:** `/bokning` (should be `/bokningar`)


3. **Kebab-case and lowercase:** Resources and paths in the URL must be written exclusively in lowercase. If a resource name consists of several words, they should be separated by a hyphen (`-`), which is called *kebab-case*.
* **Right:** `/personliga-uppgifter`
* **Wrong:** `/TJANSTER` or `/personligaUppgifter`



### Clarifications about "Collections"

In the profile's latest updates (already during the version 1.2.0 cycle and naturally carried forward into the 2.0.0 approach), Digg has clarified the concept of a *Collection* in the naming conventions. A collection is a list of resources of the same type. The profile makes it clear that backend systems can work with logical keys or UUIDs, but that resources exposed externally through the API gateway should consistently hide internal database logic (such as sequential IDs) behind a well-formed, pluralized URI.

So, even if you upgrade your tools to v2.0.0, remember: **Plural is still the law.** Don't write `/kvitto/123`; write `/kvitton/123`.

---

## Summary: Checklist for developers

If you're going to shift your mindset from 1.1.0 to 2.0.0, do the following:

1. **Start with traceability:** Review how your current APIs receive, log, and pass on HTTP headers for traceability.
2. **Look at OpenTelemetry:** If you aren't already using OpenTelemetry for logging and distributed tracing, it's time to do a Proof of Concept.
3. **Update your linting tools:** Build RAP-LP (REST API Profile Lint Processor) v2.0.0 into your build pipelines to immediately detect whether you're breaking the new API profile during development.
4. **Continue following the fundamental principles:** Make sure you still comply with [RFC 9457 for error handling](https://www.rfc-editor.org/rfc/rfc9457.html), [RFC 9110 for HTTP semantics](https://www.rfc-editor.org/rfc/rfc9110.html), and [OAuth 2.0/OpenID Connect for security](https://oauth.net/2/) .
5. **Review your resource names:** Check that all resources are nouns, plural, and written in kebab-case.


### Sources and further reading

For anyone who wants to dig deeper (and we recommend that you do), here are all the relevant links:

* **About DIGG's REST API profile:** [Sweden's Data Portal - About the profile](https://www.dataportal.se/rest-api-profil/om-rest-api-profilen)
* **Specification for traceability and correlation:** [The Data Portal section on traceability](https://www.dataportal.se/rest-api-profil/sparbarhet-och-korrelation)
* **The RAP-LP (REST API Profile Lint Processor) v2.0.0 tool:** [DIGG's GitHub repo for the Lint Processor](https://github.com/DIGG:sweden/rest-api-profil-lint-processor)
* **W3C Trace Context:** [Read the official W3C recommendation](https://www.w3.org/TR/trace-context/)
* **OpenTelemetry:** [Official documentation](https://opentelemetry.io/docs/)
* **Problem Details for error handling:** [RFC 9457 (replaces RFC 7807)](https://www.rfc-editor.org/rfc/rfc9457.html)
* **HTTP Semantics:** [RFC 9110](https://www.rfc-editor.org/rfc/rfc9110.html)
* **OAuth 2.0 / OpenID Connect:** [OAuth 2.0](https://oauth.net/2/) and [OpenID Connect](https://openid.net/connect/)
* **Pluralization and naming:** [DIGG's section on resources and naming](https://www.dataportal.se/rest-api-profil/resurser#:~:text=Namns%C3%A4ttningskonvention%20f%C3%B6r%20resurser)

*** *By adopting version 2.0.0 of the profile, you not only ensure that your API is compatible with the national infrastructure of the future—with built-in traceability, you also build a system that is infinitely nicer to operate, monitor, and troubleshoot.*
