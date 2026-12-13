import { expect, test } from '@playwright/test';

test.describe('Navigation accessibility and responsiveness', () => {
  test('blog and main-site links have distinct, accessible destinations', async ({ page }) => {
    await page.goto('/');

    const blogHomeLink = page.getByRole('link', { name: 'Bloggens startsida', exact: true });
    const mainSiteNavLink = page.getByRole('link', { name: 'Huvudsajt: pownas.se', exact: true });
    if ((page.viewportSize()?.width ?? 0) <= 700) {
      await page.locator('.nav-toggle').click();
    }

    await expect(blogHomeLink).toHaveAttribute('href', '/');
    await expect(mainSiteNavLink).toHaveAttribute('href', 'https://pownas.se/');
    await expect(page.getByRole('link', { name: 'Till bloggens startsida' })).toHaveAttribute('href', '/');
    await expect(page.getByRole('link', { name: 'Till huvudsajten pownas.se' })).toHaveAttribute('href', 'https://pownas.se/');
  });

  test('mobile menu stays within the viewport and supports keyboard navigation', async ({ page }) => {
    test.skip((page.viewportSize()?.width ?? 0) > 700, 'Only relevant for narrow viewports.');

    await page.goto('/');

    const navToggle = page.locator('.nav-toggle');
    await expect(navToggle).toContainText('Meny');
    await navToggle.click();
    await expect(navToggle).toContainText('Stäng');

    const navigation = page.locator('#site-navigation');
    await expect(navigation).toBeVisible();
    await expect(page.locator('body')).toHaveClass(/menu-open/);
    await expect(page.locator('#category-dropdown')).toBeHidden();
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

    const categoriesToggle = page.locator('.dropdown-toggle').first();
    await categoriesToggle.focus();
    await page.keyboard.press('Enter');
    await expect(categoriesToggle).toHaveAttribute('aria-expanded', 'true');

    const firstCategoryLink = page.locator('#category-dropdown a').first();
    await expect(firstCategoryLink).toBeVisible();

    await page.keyboard.press('Escape');
    await expect(categoriesToggle).toHaveAttribute('aria-expanded', 'false');
    await expect(page.locator('#category-dropdown')).toBeHidden();

    const recentPostsToggle = page.locator('.dropdown-toggle').nth(1);
    await recentPostsToggle.scrollIntoViewIfNeeded();
    await categoriesToggle.click();
    await expect(page.locator('#category-dropdown')).toBeVisible();
    await expect(recentPostsToggle).toBeVisible();
    await recentPostsToggle.click();
    await expect(recentPostsToggle).toHaveAttribute('aria-expanded', 'true');
    await expect(categoriesToggle).toHaveAttribute('aria-expanded', 'false');
    await expect(page.locator('#category-dropdown')).toBeHidden();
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
    test.skip((page.viewportSize()?.width ?? 0) <= 700, 'Only relevant for non-mobile viewports.');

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
});
