import fs from 'node:fs';
import path from 'node:path';

const src = path.resolve(__dirname, '..');

const withoutStory: Record<string, string> = {};

const filesUnder = (dir: string): string[] =>
  fs
    .readdirSync(dir, { withFileTypes: true })
    .flatMap((entry) =>
      entry.isDirectory() ? filesUnder(path.join(dir, entry.name)) : [path.join(dir, entry.name)],
    );

const storyOf = (file: string) => path.join(src, file.replace(/\.tsx$/, '.stories.tsx'));

describe('the stories', () => {
  it('give every component a story, or a reason it has none', () => {
    const missing = filesUnder(src)
      .filter((file) => file.endsWith('.tsx') && !/\.(test|stories)\.tsx$/.test(file))
      .map((file) => path.relative(src, file))
      .filter((file) => !file.startsWith('test/'))
      .filter((file) => !withoutStory[file] && !fs.existsSync(storyOf(file)));

    expect(missing).toEqual([]);
  });

  it('do not list a component that now has a story, or no longer exists', () => {
    const stale = Object.keys(withoutStory).filter(
      (file) => !fs.existsSync(path.join(src, file)) || fs.existsSync(storyOf(file)),
    );

    expect(stale).toEqual([]);
  });
});
