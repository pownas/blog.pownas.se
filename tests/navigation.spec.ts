import { expect, test } from '@playwright/test';

const usesCompactNavigation = (viewport: { width: number; height: number } | null) =>
  viewport !== null && (viewport.width <= 900 || (viewport.height > viewport.width && viewport.width <= 1050));

test.describe('Navigation accessibility and responsiveness', () => {
  test('blog and main-site links have distinct, accessible destinations', async ({ page }) => {
    await page.goto('/');

    const blogHomeLink = page.getByRole('link', { name: 'Bloggens startsida', exact: true });
    const mainSiteNavLink = page.getByRole('link', { name: 'Huvudsajt: pownas.se', exact: true });
    if (usesCompactNavigation(page.viewportSize())) {
      await page.locator('.nav-toggle').click();
    }

    await expect(blogHomeLink).toHaveAttribute('href', '/');
    await expect(mainSiteNavLink).toHaveAttribute('href', 'https://pownas.se/');
    await expect(page.getByRole('link', { name: 'Till bloggens startsida' })).toHaveAttribute('href', '/');
    await expect(page.getByRole('link', { name: 'Till huvudsajten pownas.se' })).toHaveAttribute('href', 'https://pownas.se/');
  });

  test('mobile menu stays within the viewport and supports keyboard navigation', async ({ page }) => {
    test.skip(!usesCompactNavigation(page.viewportSize()), 'Only relevant for compact navigation.');

    await page.goto('/');

    const navToggle = page.locator('.nav-toggle');
    await expect(navToggle).toContainText('Meny');
    await navToggle.click();
    await expect(navToggle).toContainText('Stäng');

    const navigation = page.locator('#site-navigation');
    await expect(navigation).toBeVisible();
    await expect(page.locator('body')).toHaveClass(/menu-open/);
    await expect(page.locator('#tag-dropdown')).toBeHidden();
    await expect(page.locator('#recent-posts-dropdown')).toBeHidden();

    const navigationBounds = await navigation.boundingBox();
    expect(navigationBounds).not.toBeNull();
    expect(navigationBounds?.height ?? 0).toBeGreaterThan(150);
    expect((navigationBounds?.width ?? 0) - (page.viewportSize()?.width ?? 0)).toBeLessThanOrEqual(1);

    const horizontalOverflow = await page.evaluate(() => {
      const { documentElement, body } = document;
      return Math.max(documentElement.scrollWidth, body.scrollWidth) - documentElement.clientWidth;
    });
    expect(horizontalOverflow).toBeLessThanOrEqual(1);

    const tagsToggle = page.locator('.dropdown-toggle').first();
    await tagsToggle.focus();
    await page.keyboard.press('Enter');
    await expect(tagsToggle).toHaveAttribute('aria-expanded', 'true');

    const firstTagLink = page.locator('#tag-dropdown a').first();
    await expect(firstTagLink).toBeVisible();

    await page.keyboard.press('Escape');
    await expect(tagsToggle).toHaveAttribute('aria-expanded', 'false');
    await expect(page.locator('#tag-dropdown')).toBeHidden();

    const recentPostsToggle = page.locator('.dropdown-toggle').nth(1);
    await recentPostsToggle.scrollIntoViewIfNeeded();
    await tagsToggle.click();
    await expect(page.locator('#tag-dropdown')).toBeVisible();
    await expect(recentPostsToggle).toBeVisible();
    await recentPostsToggle.click();
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'true');
    await expect(tagsToggle).toHaveAttribute('aria-expanded', 'false');
    await expect(page.locator('#tag-dropdown')).toBeHidden();
    const recentPostsDropdown = page.locator('#recent-posts-dropdown');
    await expect(recentPostsDropdown).toBeVisible();
    await expect(recentPostsDropdown.locator('a')).toHaveCount(11);
    const recentPostsCanScroll = await recentPostsDropdown.evaluate(dropdown =>
      dropdown.scrollHeight > dropdown.clientHeight
    );
    expect(recentPostsCanScroll).toBe(true);
    const recentPostsScrolled = await recentPostsDropdown.evaluate(dropdown => {
      dropdown.scrollTop = dropdown.scrollHeight;
      return dropdown.scrollTop > 0;
    });
    expect(recentPostsScrolled).toBe(true);
    const scrollGestureClickPrevented = await recentPostsDropdown.evaluate(dropdown => {
      const pointerEvent = (type: string, clientY: number) =>
        new PointerEvent(type, {
          bubbles: true,
          cancelable: true,
          pointerType: 'touch',
          clientX: 20,
          clientY,
        });
      dropdown.dispatchEvent(pointerEvent('pointerdown', 100));
      dropdown.dispatchEvent(pointerEvent('pointermove', 70));
      dropdown.dispatchEvent(pointerEvent('pointerup', 70));

      const click = new MouseEvent('click', { bubbles: true, cancelable: true });
      dropdown.querySelector('a')?.dispatchEvent(click);
      return click.defaultPrevented;
    });
    expect(scrollGestureClickPrevented).toBe(true);
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'true');
    await expect(page.locator('body')).toHaveClass(/menu-open/);
    await expect(page.locator('.theme-toggle--nav')).toBeVisible();

    await page.keyboard.press('Escape');
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'false');
    await page.keyboard.press('Escape');
    await expect(navToggle).toHaveAttribute('aria-expanded', 'false');
    await expect(navToggle).toContainText('Meny');
  });

  test('desktop dropdown stays inside the viewport and theme toggle remains accessible', async ({ page }) => {
    test.skip(usesCompactNavigation(page.viewportSize()), 'Only relevant for desktop navigation.');

    await page.goto('/');

    await expect(page.locator('.nav-toggle')).not.toBeVisible();

    const recentPostsToggle = page.locator('.dropdown-toggle').nth(1);
    await recentPostsToggle.click();
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'true');

    const recentPostsDropdown = page.locator('#recent-posts-dropdown');
    await expect(recentPostsDropdown.locator('a')).toHaveCount(11);
    const recentPostsCanScroll = await recentPostsDropdown.evaluate(dropdown =>
      dropdown.scrollHeight > dropdown.clientHeight
    );
    expect(recentPostsCanScroll).toBe(true);

    const dropdownBounds = await page.locator('#recent-posts-dropdown').boundingBox();
    expect(dropdownBounds).not.toBeNull();

    if (dropdownBounds) {
      const viewport = page.viewportSize();
      expect(dropdownBounds.x).toBeGreaterThanOrEqual(0);
      expect(dropdownBounds.x + dropdownBounds.width).toBeLessThanOrEqual((viewport?.width ?? 0) + 1);
    }

    await page.keyboard.press('Escape');
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'false');

    const themeToggle = page.locator('.theme-toggle--nav');
    await expect(themeToggle).toBeVisible();
    await themeToggle.focus();
    await page.keyboard.press('Enter');
    await expect(page.locator('html')).toHaveAttribute('data-theme', /dark|light/);

    await recentPostsToggle.click();
    await page.locator('main').click({ position: { x: 10, y: 300 } });
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'false');
    await expect(page.locator('#recent-posts-dropdown')).toBeHidden();
  });

  test('homepage post cards keep excerpts and metadata compactly grouped', async ({ page }) => {
    await page.goto('/');

    const largestExcerptToFooterGap = await page.locator('.home .post-card').evaluateAll(cards =>
      Math.max(...cards.map(card => {
        const excerpt = card.querySelector('.post-excerpt');
        const footer = card.querySelector('.post-footer');
        return footer.getBoundingClientRect().top - excerpt.getBoundingClientRect().bottom;
      }))
    );

    expect(largestExcerptToFooterGap).toBeLessThan(100);
  });

  test('layout adapts across phone, foldable, tablet, and desktop orientations', async ({ page }) => {
    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto('/');
    await expect(page.locator('.nav-toggle')).toBeVisible();
    await expect(page.locator('#site-navigation')).toBeHidden();

    const viewports = [
      { name: 'phone portrait', width: 390, height: 844 },
      { name: 'phone landscape', width: 844, height: 390 },
      { name: 'foldable portrait', width: 744, height: 1133 },
      { name: 'foldable landscape', width: 1133, height: 744 },
      { name: 'iPad portrait', width: 820, height: 1180 },
      { name: 'iPad Duo landscape', width: 1024, height: 768 },
      { name: 'iPad landscape', width: 1180, height: 820 },
      { name: 'desktop portrait', width: 1280, height: 1024 },
      { name: 'desktop breakpoint', width: 1321, height: 900 },
      { name: 'desktop wide', width: 1440, height: 900 },
    ];

    for (const viewport of viewports) {
      await test.step(viewport.name, async () => {
        await page.setViewportSize({ width: viewport.width, height: viewport.height });

        const compactNavigation = usesCompactNavigation(viewport);
        const navToggle = page.locator('.nav-toggle');
        const navigation = page.locator('#site-navigation');
        if (compactNavigation) {
          await expect(navToggle).toBeVisible();
          await expect(navigation).toBeHidden();
        } else {
          await expect(navToggle).toBeHidden();
          await expect(navigation).toBeVisible();
        }

        const bounds = await page.evaluate(() => {
          const title = document.querySelector('.site-title')!.getBoundingClientRect();
          const nav = document.querySelector('.site-nav')!.getBoundingClientRect();
          const card = document.querySelector('.home .post-card')!.getBoundingClientRect();
          return {
            titleHeight: title.height,
            titleRight: title.right,
            navLeft: nav.left,
            navRight: nav.right,
            cardLeft: card.left,
            cardRight: card.right,
            documentWidth: document.documentElement.scrollWidth,
          };
        });

        expect(bounds.titleHeight).toBeLessThan(60);
        expect(bounds.titleRight).toBeLessThanOrEqual(bounds.navLeft + 1);
        expect(bounds.navRight).toBeLessThanOrEqual(viewport.width + 1);
        expect(bounds.cardLeft).toBeGreaterThanOrEqual(0);
        expect(bounds.cardRight).toBeLessThanOrEqual(viewport.width + 1);
        expect(bounds.documentWidth).toBeLessThanOrEqual(viewport.width + 1);
      });
    }
  });
});
