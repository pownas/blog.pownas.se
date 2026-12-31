(function() {
      try {
        // Hämta sparad temainställning (garantera att vi faktiskt läser från localStorage)
        const savedTheme = localStorage.getItem('theme') || (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');

        // Kontrollera om vi har ett sparat tema och använd det direkt
        if (savedTheme === 'light' || savedTheme === 'dark') {
          document.documentElement.setAttribute('data-theme', savedTheme);
          console.log('Applied saved theme:', savedTheme);
        }
        // Annars använd systemets inställning
        else {
          const prefersDarkMode = window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
          const defaultTheme = prefersDarkMode ? 'dark' : 'light';
          document.documentElement.setAttribute('data-theme', defaultTheme);

          // Spara systemets inställning som default
          if (window.localStorage) {
            localStorage.setItem('theme', defaultTheme);
            console.log('Saved system preference as default theme:', defaultTheme);
          }
        }
      } catch (e) {
        // Fallback om localStorage inte är tillgängligt
        console.error('Theme setting error:', e);
      }
    })();

let mermaidInitialized = false;
let mermaidLoadPromise;

    function loadMermaidScript() {
      if (window.mermaid) {
        return Promise.resolve(window.mermaid);
      }

      if (!mermaidLoadPromise) {
        mermaidLoadPromise = new Promise((resolve, reject) => {
          const scriptUrl = document.body.dataset.mermaidSrc;
          if (!scriptUrl) {
            reject(new Error('Mermaid script URL is not configured.'));
            return;
          }

          const script = document.createElement('script');
          script.src = scriptUrl;
          script.onload = () => {
            if (window.mermaid) {
              resolve(window.mermaid);
            } else {
              reject(new Error('Mermaid script loaded without exposing its API.'));
            }
          };
          script.onerror = () => reject(new Error('Failed to load the Mermaid script.'));
          document.head.appendChild(script);
        });
      }

      return mermaidLoadPromise;
    }

    function getMermaidTheme() {
      return document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'default';
    }

    function getMermaid() {
      if (!window.mermaid) {
        throw new Error('Mermaid is not available on the page.');
      }

      if (!mermaidInitialized) {
        window.mermaid.initialize({
          startOnLoad: false,
          suppressErrorRendering: true,
          securityLevel: 'antiscript',
          theme: getMermaidTheme()
        });
        mermaidInitialized = true;
      }

      return window.mermaid;
    }

    function findMermaidBlocks(root = document) {
      return Array.from(root.querySelectorAll('pre.mermaid:not([data-mermaid-failed]), pre:not([data-mermaid-failed]) > code.language-mermaid'))
        .map((node) => {
          if (node.matches('pre.mermaid')) {
            return {
              sourceNode: node,
              blockNode: node,
              source: decodeHtmlEntities(node.innerHTML.trim())
            };
          }

          const blockNode = node.parentElement;
          return blockNode ? {
            sourceNode: node,
            blockNode,
            source: decodeHtmlEntities(node.textContent?.trim() || '')
          } : null;
        })
        .filter((block) => block && block.source);
    }

    function decodeHtmlEntities(value) {
      const entities = {
        '&amp;': '&',
        '&lt;': '<',
        '&gt;': '>',
        '&quot;': '"',
        '&#39;': "'"
      };

      return value.replace(/&(?:amp|lt|gt|quot|#39);/g, entity => entities[entity]);
    }

    async function renderMermaidDiagrams(root = document) {
      const mermaidBlocks = findMermaidBlocks(root);

      if (!mermaidBlocks.length) {
        return;
      }

      await loadMermaidScript();
      const mermaid = getMermaid();

      for (const [index, mermaidBlock] of mermaidBlocks.entries()) {
        const { blockNode, source } = mermaidBlock;
        const fallbackNode = blockNode.cloneNode(true);
        const diagramNode = document.createElement('div');
        diagramNode.className = 'mermaid-diagram';
        blockNode.replaceWith(diagramNode);

        try {
          const renderId = `mermaid-diagram-${Date.now()}-${index}`;
          const { svg, bindFunctions } = await mermaid.render(renderId, source);
          diagramNode.innerHTML = svg;
          bindFunctions?.(diagramNode);
        } catch (error) {
          fallbackNode.setAttribute('data-mermaid-failed', 'true');
          diagramNode.replaceWith(fallbackNode);

          const errorMessage = document.createElement('p');
          errorMessage.className = 'mermaid-error';
          errorMessage.textContent = 'Mermaid-diagrammet kunde inte renderas. Visar källkoden i stället.';
          fallbackNode.insertAdjacentElement('beforebegin', errorMessage);

          console.error('Failed to render Mermaid diagram:', error);
        }
      }
    }

    window.renderMermaidDiagrams = renderMermaidDiagrams;

    function slugifyHeadingText(text) {
      return (text || '')
        .toLowerCase()
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .replace(/[^a-z0-9\s-]/g, '')
        .trim()
        .replace(/\s+/g, '-')
        .replace(/-+/g, '-');
    }

    function legacyHeadingId(text) {
      return (text || '')
        .toLowerCase()
        .normalize('NFC')
        .replace(/[^\p{L}\p{N}\s-]/gu, '')
        .trim()
        .replace(/\s+/g, '-')
        .replace(/-+/g, '-');
    }

    function ensurePostHeadingIds(root = document) {
      const headings = [];

      if (typeof root.querySelectorAll === 'function') {
        headings.push(...root.querySelectorAll('.post.h-entry .post-title, .post.h-entry .post-content h1, .post.h-entry .post-content h2, .post.h-entry .post-content h3, .post.h-entry .post-content h4, .post.h-entry .post-content h5'));
      }

      if (!headings.length) {
        return;
      }

      const headingIds = new Set(headings.map((heading) => heading.id).filter(Boolean));
      const usedIds = new Set(
        Array.from(document.querySelectorAll('[id]'))
          .map((element) => element.id)
          .filter((id) => id && !headingIds.has(id))
      );

      headings.forEach((heading, index) => {
        const text = heading.textContent || '';
        const existingId = heading.id;
        const baseId = existingId && existingId !== slugifyHeadingText(text)
          ? existingId
          : legacyHeadingId(text) || `section-${index + 1}`;
        let candidateId = baseId;
        let suffix = 2;

        while (usedIds.has(candidateId)) {
          candidateId = `${baseId}-${suffix}`;
          suffix += 1;
        }

        if (existingId && existingId !== candidateId && !usedIds.has(existingId)) {
          const alias = document.createElement('span');
          alias.id = existingId;
          heading.before(alias);
          usedIds.add(existingId);
        }

        heading.id = candidateId;
        usedIds.add(candidateId);
      });
    }

    function enhanceHeadingAnchors(root = document) {
      const postContents = [];

      if (root instanceof Element && root.matches('.post.h-entry .post-content')) {
        postContents.push(root);
      }

      if (typeof root.querySelectorAll === 'function') {
        postContents.push(...root.querySelectorAll('.post.h-entry .post-content'));
      }

      postContents.forEach((postContent) => {
        postContent.querySelectorAll('h1, h2, h3, h4, h5').forEach((heading) => {
          if (heading.dataset.headingAnchorEnhanced === 'true') {
            return;
          }

          if (!heading.id) {
            return;
          }

          const headingText = heading.textContent?.trim();

          if (!heading.id || !headingText) {
            return;
          }

          const textWrapper = document.createElement('span');
          textWrapper.className = 'heading-anchor-text';

          while (heading.firstChild) {
            textWrapper.appendChild(heading.firstChild);
          }

          const anchor = document.createElement('a');
          anchor.className = 'heading-anchor';
          anchor.href = `#${heading.id}`;
          const isEnglish = document.documentElement.lang.toLowerCase().startsWith('en');
          anchor.setAttribute(
            'aria-label',
            isEnglish ? `Link to heading "${headingText}"` : `Länka till rubriken "${headingText}"`
          );
          anchor.innerHTML = `
            <svg viewBox="0 0 24 24" aria-hidden="true" focusable="false">
              <path d="M10.59 13.41a1.996 1.996 0 0 0 2.82 0l3.18-3.18a2 2 0 1 0-2.82-2.82l-1.06 1.06" />
              <path d="M13.41 10.59a1.996 1.996 0 0 0-2.82 0l-3.18 3.18a2 2 0 1 0 2.82 2.82l1.06-1.06" />
            </svg>
          `;

          heading.append(anchor, textWrapper);
          heading.dataset.headingAnchorEnhanced = 'true';
        });
      });
    }

    function buildPostTableOfContents(root = document) {
      const postLayouts = [];

      if (root instanceof Element && root.matches('[data-post-layout]')) {
        postLayouts.push(root);
      }

      if (typeof root.querySelectorAll === 'function') {
        postLayouts.push(...root.querySelectorAll('[data-post-layout]'));
      }

      postLayouts.forEach((postLayout) => {
        if (postLayout.dataset.postTocEnhanced === 'true') {
          return;
        }

        const article = postLayout.querySelector('.post.h-entry');
        const tocContainer = postLayout.querySelector('[data-post-toc-container]');
        const tocList = postLayout.querySelector('[data-post-toc-list]');

        if (!article || !tocContainer || !tocList) {
          return;
        }

        const headingCandidates = [];
        const postTitle = article.querySelector('.post-title[id]');

        if (postTitle) {
          headingCandidates.push(postTitle);
        }

        headingCandidates.push(...article.querySelectorAll('.post-content h1[id], .post-content h2[id], .post-content h3[id], .post-content h4[id], .post-content h5[id]'));

        const seenIds = new Set();
        const tocHeadings = headingCandidates.filter((heading) => {
          const headingText = heading.textContent?.trim();

          if (!heading.id || !headingText || seenIds.has(heading.id)) {
            return false;
          }

          seenIds.add(heading.id);
          return true;
        });

        if (tocHeadings.length < 2) {
          return;
        }

        tocList.innerHTML = '';
        const outlineStack = [];

        tocHeadings.forEach((heading) => {
          const levelMatch = heading.tagName.match(/^H([1-5])$/);
          const level = levelMatch ? Number(levelMatch[1]) : 1;
          while (outlineStack.length && outlineStack[outlineStack.length - 1].level >= level) {
            outlineStack.pop();
          }

          const parentItem = outlineStack.length ? outlineStack[outlineStack.length - 1].item : null;
          let list = tocList;

          if (parentItem) {
            list = parentItem.querySelector(':scope > .post-toc__sublist');

            if (!list) {
              list = document.createElement('ol');
              list.className = 'post-toc__sublist';
              parentItem.appendChild(list);
            }
          }

          const item = document.createElement('li');
          const link = document.createElement('a');

          item.className = 'post-toc__item';
          item.dataset.level = String(level);

          link.className = 'post-toc__link';
          link.href = `#${heading.id}`;
          link.textContent = heading.textContent?.trim() || heading.id;
          link.style.setProperty('--toc-level', String(level));
          link.dataset.headingId = heading.id;

          item.appendChild(link);
          list.appendChild(item);
          outlineStack.push({ level, item });
        });

        const links = Array.from(tocList.querySelectorAll('.post-toc__link'));
        const linksById = new Map(links.map((link) => [link.dataset.headingId, link]));
        const toggleButton = postLayout.querySelector('[data-post-toc-toggle]');
        const closeButton = tocContainer.querySelector('[data-post-toc-close]');
        const desktopQuery = window.matchMedia('(min-width: 1280px)');
        const headingOffset = 128;
        let activeId = '';

        const updateTocPresentation = () => {
          if (desktopQuery.matches) {
            tocContainer.hidden = false;
            delete tocContainer.dataset.open;
            toggleButton.hidden = true;
            toggleButton.setAttribute('aria-expanded', 'false');
            return;
          }

          tocContainer.hidden = tocContainer.dataset.open !== 'true';
          toggleButton.hidden = false;
          toggleButton.setAttribute('aria-expanded', String(tocContainer.dataset.open === 'true'));
        };

        const closeToc = (returnFocus = false) => {
          delete tocContainer.dataset.open;
          updateTocPresentation();

          if (returnFocus) {
            toggleButton.focus();
          }
        };

        toggleButton.addEventListener('click', () => {
          if (tocContainer.dataset.open === 'true') {
            closeToc();
            return;
          }

          tocContainer.dataset.open = 'true';
          updateTocPresentation();
          closeButton.focus();
        });

        closeButton.addEventListener('click', () => closeToc(true));
        desktopQuery.addEventListener('change', updateTocPresentation);
        document.addEventListener('keydown', (event) => {
          if (event.key === 'Escape' && !desktopQuery.matches && tocContainer.dataset.open === 'true') {
            closeToc(true);
          }
        });

        const setActiveHeading = (id) => {
          if (!id || id === activeId) {
            return;
          }

          activeId = id;
          links.forEach((link) => {
            const isActive = link.dataset.headingId === id;
            link.classList.toggle('is-active', isActive);

            if (isActive) {
              link.setAttribute('aria-current', 'location');
            } else {
              link.removeAttribute('aria-current');
            }
          });
        };

        const resolveCurrentHeading = () => {
          const bottomThreshold = 2;
          const isAtPageBottom = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - bottomThreshold;

          if (isAtPageBottom) {
            setActiveHeading(tocHeadings[tocHeadings.length - 1].id);
            return;
          }

          let currentHeading = tocHeadings[0];

          for (const heading of tocHeadings) {
            if (heading.getBoundingClientRect().top - headingOffset <= 0) {
              currentHeading = heading;
              continue;
            }

            break;
          }

          setActiveHeading(currentHeading.id);
        };

        tocList.addEventListener('click', (event) => {
          const link = event.target instanceof Element ? event.target.closest('.post-toc__link') : null;

          if (!link) {
            return;
          }

          const headingId = link.getAttribute('data-heading-id');

          if (headingId) {
            setActiveHeading(headingId);

            if (!desktopQuery.matches && tocContainer.dataset.open === 'true') {
              window.setTimeout(() => {
                const heading = document.getElementById(headingId);
                heading?.setAttribute('tabindex', '-1');
                heading?.focus({ preventScroll: true });
                closeToc();
              }, 0);
            }
          }
        });

        if ('IntersectionObserver' in window) {
          const observer = new IntersectionObserver(() => {
            resolveCurrentHeading();
          }, {
            root: null,
            rootMargin: `-${headingOffset}px 0px -65% 0px`,
            threshold: [0, 0.25, 0.5, 1]
          });

          tocHeadings.forEach((heading) => observer.observe(heading));
        }

        window.addEventListener('scroll', resolveCurrentHeading, { passive: true });
        window.addEventListener('resize', resolveCurrentHeading, { passive: true });

        let hashId = '';
        try {
          hashId = decodeURIComponent(window.location.hash.slice(1));
        } catch {
          hashId = window.location.hash.slice(1);
        }

        if (hashId && linksById.has(hashId)) {
          setActiveHeading(hashId);
        } else {
          resolveCurrentHeading();
        }

        tocContainer.hidden = false;
        updateTocPresentation();
        postLayout.dataset.postTocEnhanced = 'true';
      });
    }

    window.enhanceHeadingAnchors = enhanceHeadingAnchors;
    window.buildPostTableOfContents = buildPostTableOfContents;

    if (document.readyState === 'loading') {
      document.addEventListener('DOMContentLoaded', () => {
        void renderMermaidDiagrams();
        ensurePostHeadingIds();
        enhanceHeadingAnchors();
        buildPostTableOfContents();
      }, { once: true });
    } else {
      void renderMermaidDiagrams();
      ensurePostHeadingIds();
      enhanceHeadingAnchors();
      buildPostTableOfContents();
    }

document.addEventListener('DOMContentLoaded', function() {
    const root = document.documentElement;
    const isEnglish = root.lang.toLowerCase().startsWith('en');
    const body = document.body;
    const nav = document.querySelector('.site-nav');
    const navToggle = document.querySelector('.nav-toggle');
    const navToggleText = navToggle ? navToggle.querySelector('.nav-toggle__text') : null;
    const navPanel = document.getElementById('site-navigation');
    const dropdowns = Array.from(document.querySelectorAll('.dropdown'));
    const recentPostsDropdown = document.getElementById('recent-posts-dropdown');
    const themeButtons = Array.from(document.querySelectorAll('[data-theme-toggle]'));
    let menuOpen = false;
    let recentPostsTouchStart = null;
    let recentPostsScrollGesture = false;
    let recentPostsScrollReset = null;

    function applyTheme(theme) {
      const nextTheme = theme === 'dark' ? 'dark' : 'light';
      root.setAttribute('data-theme', nextTheme);
      localStorage.setItem('theme', nextTheme);

      themeButtons.forEach(function(button) {
        const icon = button.querySelector('.theme-icon');
        const text = button.querySelector('.theme-text');
        const nextLabel = nextTheme === 'dark' ? button.dataset.labelDark : button.dataset.labelLight;

        if (nextLabel) {
          button.setAttribute('aria-label', nextLabel);
        }
        if (icon) {
          icon.textContent = nextTheme === 'dark' ? '🌙' : '☀️';
        }
        if (text) {
          text.textContent = button.dataset.buttonText || '';
        }
      });
    }

    function getTheme() {
      return root.getAttribute('data-theme') || 'light';
    }

    themeButtons.forEach(function(button) {
      button.addEventListener('click', function() {
        applyTheme(getTheme() === 'dark' ? 'light' : 'dark');
      });
    });

    applyTheme(getTheme());

    if (!nav || !navToggle || !navPanel) {
      return;
    }

    function usesCompactNavigation() {
      return window.getComputedStyle(navToggle).display !== 'none';
    }

    function closeDropdown(dropdown, options) {
      const settings = options || {};
      const toggle = dropdown.querySelector('.dropdown-toggle');
      const content = dropdown.querySelector('.dropdown-content');

      dropdown.classList.remove('is-open', 'dropdown--align-end');
      toggle.setAttribute('aria-expanded', 'false');
      content.hidden = true;

      if (settings.focusToggle) {
        toggle.focus();
      }
    }

    function closeAllDropdowns(except) {
      dropdowns.forEach(function(dropdown) {
        if (dropdown !== except) {
          closeDropdown(dropdown);
        }
      });
    }

    function updateDropdownPosition(dropdown) {
      if (usesCompactNavigation()) {
        dropdown.classList.remove('dropdown--align-end');
        return;
      }

      const content = dropdown.querySelector('.dropdown-content');
      requestAnimationFrame(function() {
        dropdown.classList.remove('dropdown--align-end');
        const bounds = content.getBoundingClientRect();

        if (bounds.right > window.innerWidth - 16) {
          dropdown.classList.add('dropdown--align-end');
        }
      });
    }

    function openDropdown(dropdown, options) {
      const settings = options || {};
      const toggle = dropdown.querySelector('.dropdown-toggle');
      const content = dropdown.querySelector('.dropdown-content');

      closeAllDropdowns(dropdown);
      dropdown.classList.add('is-open');
      toggle.setAttribute('aria-expanded', 'true');
      content.hidden = false;
      updateDropdownPosition(dropdown);

      if (settings.focusFirstLink) {
        const firstLink = content.querySelector('a');
        if (firstLink) {
          firstLink.focus();
        }
      }
    }

    function updateNavToggleLabel(isOpen) {
      navToggle.setAttribute(
        'aria-label',
        isOpen
          ? (isEnglish ? 'Close menu' : 'Stäng meny')
          : (isEnglish ? 'Open menu' : 'Öppna meny')
      );

      if (navToggleText) {
        navToggleText.textContent = isOpen
          ? (isEnglish ? 'Close' : 'Stäng')
          : (isEnglish ? 'Menu' : 'Meny');
      }
    }

    function setMenuOpen(nextState) {
      menuOpen = nextState;
      nav.classList.toggle('is-open', nextState);
      navToggle.classList.toggle('is-open', nextState);
      navToggle.setAttribute('aria-expanded', String(nextState));
      updateNavToggleLabel(nextState);
      navPanel.hidden = usesCompactNavigation() ? !nextState : false;
      body.classList.toggle('menu-open', usesCompactNavigation() && nextState);

      if (!nextState) {
        closeAllDropdowns();
      }
    }

    dropdowns.forEach(function(dropdown) {
      const toggle = dropdown.querySelector('.dropdown-toggle');
      const content = dropdown.querySelector('.dropdown-content');

      toggle.addEventListener('click', function(event) {
        event.preventDefault();
        event.stopPropagation();

        if (dropdown.classList.contains('is-open')) {
          closeDropdown(dropdown);
          return;
        }

        openDropdown(dropdown);
      });

      toggle.addEventListener('keydown', function(event) {
        if (event.key === 'Enter' || event.key === ' ') {
          event.preventDefault();
          toggle.click();
        }

        if (event.key === 'ArrowDown') {
          event.preventDefault();
          openDropdown(dropdown, { focusFirstLink: true });
        }

        if (event.key === 'Escape') {
          if (dropdown.classList.contains('is-open')) {
            event.preventDefault();
            event.stopPropagation();
            closeDropdown(dropdown, { focusToggle: true });
          }
        }
      });

      content.addEventListener('keydown', function(event) {
        if (event.key === 'Escape') {
          event.preventDefault();
          event.stopPropagation();
          closeDropdown(dropdown, { focusToggle: true });
        }
      });
    });

    if (recentPostsDropdown) {
      recentPostsDropdown.addEventListener('pointerdown', function(event) {
        if (event.pointerType === 'touch') {
          if (recentPostsScrollReset) {
            window.clearTimeout(recentPostsScrollReset);
            recentPostsScrollReset = null;
          }
          recentPostsTouchStart = { x: event.clientX, y: event.clientY };
          recentPostsScrollGesture = false;
        }
      });

      recentPostsDropdown.addEventListener('pointermove', function(event) {
        if (!recentPostsTouchStart || event.pointerType !== 'touch') {
          return;
        }

        const deltaX = Math.abs(event.clientX - recentPostsTouchStart.x);
        const deltaY = Math.abs(event.clientY - recentPostsTouchStart.y);
        if (deltaY > 10 && deltaY > deltaX) {
          recentPostsScrollGesture = true;
        }
      });

      function finishRecentPostsTouch() {
        if (!recentPostsTouchStart) {
          return;
        }

        recentPostsTouchStart = null;
        if (recentPostsScrollReset) {
          window.clearTimeout(recentPostsScrollReset);
        }
        recentPostsScrollReset = window.setTimeout(function() {
          recentPostsScrollGesture = false;
        }, 500);
      }

      recentPostsDropdown.addEventListener('pointerup', finishRecentPostsTouch);
      recentPostsDropdown.addEventListener('pointercancel', finishRecentPostsTouch);
    }

    navToggle.addEventListener('click', function() {
      setMenuOpen(!menuOpen);
    });

    navPanel.addEventListener('click', function(event) {
      if (recentPostsScrollGesture && event.target.closest('#recent-posts-dropdown a[href]')) {
        event.preventDefault();
        recentPostsScrollGesture = false;
        if (recentPostsScrollReset) {
          window.clearTimeout(recentPostsScrollReset);
          recentPostsScrollReset = null;
        }
        return;
      }

      const clickedLink = event.target.closest('a[href]');
      if (clickedLink && usesCompactNavigation()) {
        setMenuOpen(false);
      }
    });

    document.addEventListener('click', function(event) {
      if (!nav.contains(event.target)) {
        closeAllDropdowns();

        if (usesCompactNavigation() && menuOpen) {
          setMenuOpen(false);
        }
      }
    });

    document.addEventListener('keydown', function(event) {
      if (event.key !== 'Escape') {
        return;
      }

      const openDropdown = dropdowns.find(function(dropdown) {
        return dropdown.classList.contains('is-open');
      });

      if (openDropdown) {
        closeDropdown(openDropdown, { focusToggle: true });
        return;
      }

      if (usesCompactNavigation() && menuOpen) {
        setMenuOpen(false);
        navToggle.focus();
      }
    });

    function syncNavigation() {
      if (!usesCompactNavigation()) {
        navPanel.hidden = false;
        body.classList.remove('menu-open');
        closeAllDropdowns();
        menuOpen = false;
        nav.classList.remove('is-open');
        navToggle.classList.remove('is-open');
        navToggle.setAttribute('aria-expanded', 'false');
        updateNavToggleLabel(false);
        return;
      }

      navPanel.hidden = !menuOpen;
      closeAllDropdowns();
      nav.classList.toggle('is-open', menuOpen);
      navToggle.classList.toggle('is-open', menuOpen);
      body.classList.toggle('menu-open', menuOpen);
      updateNavToggleLabel(menuOpen);
    }

    window.addEventListener('resize', function() {
      syncNavigation();
      dropdowns.forEach(function(dropdown) {
        if (dropdown.classList.contains('is-open')) {
          updateDropdownPosition(dropdown);
        }
      });
    });

    syncNavigation();
  });
