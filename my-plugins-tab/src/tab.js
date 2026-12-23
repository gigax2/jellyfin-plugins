(function () {
    'use strict';
    // The page filters by whatever category is in its address. This one is set in the catalogs of the plugins.
    var CATEGORY = 'gigax2';
    var LABEL = 'My plugins';
    var watched;

    function open() {
        var parts = location.hash.split('?');
        var params = new URLSearchParams(parts[1]);
        params.set('category', CATEGORY);
        location.replace(parts[0] + '?' + params);
    }

    function isActive(chip) {
        return chip.classList.contains('MuiChip-colorPrimary');
    }

    function update() {
        var page = document.getElementById('pluginsPage');
        var line = page && page.querySelector('.MuiDivider-vertical');
        if (!line) return;

        var row = line.parentElement;
        // All, Available, Installed | All, Administration, General, Anime, Books, Live TV, Movies & Shows, Music, Subtitles, Other
        var chips = Array.from(row.children).filter(function (c) { return c.matches('.MuiChip-root:not(.myPluginsTab)'); });
        if (chips.length !== 13) return;

        var liveTv = chips[8];
        var tab = row.querySelector('.myPluginsTab');
        if (!tab) {
            tab = liveTv.cloneNode(true);
            tab.querySelector('.MuiChip-label').textContent = LABEL;
            tab.addEventListener('click', open);
            tab.addEventListener('keydown', function (e) {
                if (e.key !== 'Enter' && e.key !== ' ') return;
                e.preventDefault();
                open();
            });
            chips[3].after(tab);
            liveTv.style.display = 'none';
        }

        // With this category in the address, the page highlights none of its own ones.
        var active = !chips.slice(3).some(isActive);
        var like = chips.slice(0, 3).find(function (c) { return isActive(c) === active; });
        var classes = like && like.className + ' myPluginsTab';
        if (classes && tab.className !== classes) tab.className = classes;

        if (watched !== row) {
            watched = row;
            observer.observe(row, { subtree: true, attributes: true, attributeFilter: [ 'class' ] });
        }
    }

    var observer = new MutationObserver(update);
    observer.observe(document.body, { subtree: true, childList: true });
})();
