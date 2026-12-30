---
title: 'Advanced Software Architecture: Complexity, Residuality Theory, and Antifragile Systems'
date: '2026-11-28T00:00:00+00:00'
translationId: 2026-11-28-avancerad-mjukvaruarkitektur-residuality
tags: ["arkitektur", "konferens", "systemutveckling", "mjukvaruarkitektur", "residuality-theory", "antifragilitet", "komplexitet", "systemdesign"]
summary: Reflections and lessons learned during three intensive days on the Advanced Software Architect course with Barry O'Reilly and 20 fellow architects.
---

Over three intensive days, November 25–27, 2026, I attended the **Advanced Software Architect** course with Barry O’Reilly and 20 engaged colleagues in software architecture.

The course challenged several traditional assumptions about how we design and build software systems. Instead of trying to find the perfect blueprint from the start, the focus was on making sustainable architectural decisions despite uncertainty, time pressure, and constant change.

<!--more-->

## From engineering certainty to complexity

The traditional *Engineering Paradigm* often assumes that we can gather fixed requirements, break the problem into smaller parts, and arrive at the correct solution step by step. This works well when the problem is predictable. But many modern systems evolve in environments where conditions change and cause and effect cannot always be understood in advance.

In relation to the Cynefin framework and the Stacey Matrix, much of today's system development takes place in the complex domain. There, it is not always possible to plan our way to the right answer. Instead, we need to experiment, sense what happens, and adapt—often described as *probe–sense–respond*.

During the course, this was contrasted with a *Residuality Paradigm*:

| Dimension | Engineering Paradigm | Residuality Paradigm |
|---|---|---|
| Starting point | Certainty and fixed requirements | Uncertainty and change |
| Ideal | Perfect abstractions | Survival and adaptation over time |
| Method | Reductionism and linear problem-solving | Complexity theory, metaphors, narratives, and simulation |
| Goal | To be right at every individual step | To design parts that hold up as circumstances change |

This isn't about engineering having no value, but about complementing it with a perspective that accounts for what we don't yet know.

### Linear and lateral thinking

Another important insight was the difference between linear and lateral thinking:

- **Linear thinking**, inspired by George Pólya and *How to Solve It*, is concrete and goal-oriented. It works well when we need to follow the logic step by step to a clear answer.
- **Lateral thinking**, associated with Edward de Bono, is about exploring alternative perspectives and asking questions such as "What if...?" It helps us challenge assumptions and see more possible solutions.

An architect needs to use both. We can explore and experiment in safe test environments before deciding on a structure—without requiring every early assumption to prove correct.

## From fragile to antifragile architecture

Inspired by Nassim Nicholas Taleb's *Incerto* book series, we discussed how systems respond to stress and unexpected events:

1. **Fragile – the coffee cup:** breaks when struck.
2. **Robust – the concrete pig:** withstands a strike, but isn't changed by it.
3. **Resilient – the tree:** can be damaged by a storm but recovers.
4. **Antifragile – muscles or the immune system:** grow stronger and better adapted through a suitable amount of stress and feedback.

For software architecture, then, it is not always enough for the system to withstand load or recover after an outage. We also want to create conditions for learning from disruptions and improving the system over time. That doesn't mean every stress is beneficial, but that we can design systems and ways of working so that experiences from change are turned into better capabilities.

## Residuality Theory: stressors, attractors, and residues

The core of the course was *Residuality Theory*. A *residue* can be described as an architectural component that remains and continues to support the system when it is exposed to stress, change, and uncertainty. The work is about understanding which parts need to survive different future conditions—and how we can design them without building a separate solution for every conceivable scenario.

The method can be summarized in three steps:

### 1. Identify stressors

Instead of relying only on ordinary functional requirements, we identify concrete scenarios that could change the business's conditions. PESTLE helps us broaden the perspective:

| Factor | Examples of stressors |
|---|---|
| **Political** | Changed tax rules, public-sector requirements, or geopolitical crises |
| **Economic** | Rapid interest-rate changes affecting customer demand |
| **Social** | Changing behaviors or many customers logging in simultaneously after news breaks |
| **Technological** | New cyber threats, platform changes, or an external provider outage |
| **Legal** | New regulations, such as changed requirements for data protection or financial reporting |
| **Environmental** | Extreme weather affecting data centers or electricity supply |

Scenarios can also come from the business model. For example, a sharp drop in interest rates could lead to a large increase in customers wanting to renegotiate their loans. That may be a positive business event while also creating technical load.

### 2. Identify attractors

An *attractor* is a stable state or recurring behavior pattern that the system settles into when affected by a stressor. For each scenario, we can ask:

- **Business impact:** Which business goal is affected or threatened?
- **Detection:** How will we know the stressor has occurred?
- **Business response:** What does the business need to do in the new situation?

### 3. Design residues with leverage

When we compare many stressors, we can look for recurring needs. A decoupled residue that handles a common change may then be useful in several scenarios. That's the leverage the method seeks: not a separate solution for each event, but smaller components that can contribute in several different situations.

## Practical example: mortgage system and an incidence matrix

During the course labs, we worked with a mortgage and credit system, among other things. One scenario was a new requirement for a customer to share verified loan data with another bank with one click and their consent, using a standardized data contract. This was an exercise scenario for exploring the architecture, not a claim about a specific current legal requirement.

To make it visible how different changes might affect the system, we can create an incidence matrix. The rows are stressors and the columns are system components. In this example, a one means the stressor is assessed to affect the component; a zero means it does not.

{.incidence-matrix}
| Stressor | Customer portal | Sign-in | Application engine | Credit check | Sharing service | Database layer | Breadth |
|---|---:|---:|---:|---:|---:|---:|---:|
| New version of MSSQL Server; the old one loses support | 0 | 0 | 1 | 0 | 0 | 1 | **2** |
| Critical vulnerability in Windows Server requires patching or Linux | 1 | 1 | 1 | 1 | 1 | 0 | **5** |
| NTLM must be removed due to stricter security requirements | 1 | 1 | 0 | 0 | 1 | 0 | **3** |
| Bootstrap needs to be upgraded to a new major version | 1 | 0 | 0 | 0 | 0 | 0 | **1** |
| .NET or Blazor gets a breaking change in a new LTS version | 1 | 1 | 1 | 1 | 1 | 0 | **5** |
| A central NuGet package is abandoned | 0 | 0 | 1 | 0 | 1 | 0 | **2** |
| New requirement in the exercise scenario: customer must be able to share data with other banks | 1 | 1 | 0 | 0 | 1 | 1 | **4** |
| **Total per component** | **5** | **4** | **3** | **2** | **5** | **2** | — |

The matrix makes potential dependencies easier to discuss. The customer portal and sharing service are affected by several scenarios, and a platform change affects many components. That's a signal to investigate further—not a complete measure of risk or criticality. The number of hits by itself says nothing about how likely or severe the scenarios are.

In the exercise, we could then reason about possible residues:

1. **Isolated identity and access management:** Keep authentication solutions and their changes behind a clear interface so a change doesn't spread throughout the entire system.
2. **Platform-independent service contracts:** Separate core services from specific platforms using stable APIs. Asynchronous fan-out can be an option when several recipients need the same data.
3. **Anti-Corruption Layer:** Encapsulate external packages and database-specific logic behind your own interfaces to reduce dependencies on individual implementations.

Which residues are appropriate depends on the business and the systems. The matrix is input for discussion and experimentation, not an automatic blueprint for the solution.

## Five pitfalls in stressor analysis

During the course, we also discussed common mistakes when starting to work with stressors:

1. **Focusing too narrowly.** If we list only scenarios we already consider likely, we may miss events that reveal important dependencies.
2. **Thinking only about technology.** Server failures and network outages are relevant, but changes in the business model, market, and regulations can affect the system just as much.
3. **Rejecting costs too early.** Before we know how several scenarios are connected, one shared residue may be simpler than many separate solutions.
4. **Formulating stressors too vaguely.** "New legislation" is hard to analyze. A concrete scenario gives us a better basis for discussing impact.
5. **Getting stuck in our own bubble.** Without understanding the business and its surroundings, stressors can easily become irrelevant.

## My key takeaways

Three days with Barry O’Reilly and 20 experienced fellow architects gave me both theory and tools I can use in everyday work. Above all, I take away three things:

- **Stop chasing the perfect blueprint.** Design for change and uncertainty instead of locking the system to assumptions that will age.
- **Use stressors as a design tool.** By examining both technical and business changes, we can find dependencies before they become urgent.
- **Look for residues with leverage.** Good architecture isn't about building the most; it's about finding sustainable components that help the system adapt.

For me, the clearest message from the course was that architecture isn't a finished blueprint. It's an ongoing ability to learn, choose, and change when the world doesn't follow the plan.

```