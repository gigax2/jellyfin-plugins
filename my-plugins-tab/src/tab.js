(function () {
    'use strict';
    var LABEL = 'My plugins';
    // In the page's address while the tab is selected, so that it is still selected after a reload or going back.
    var PARAM = 'myPlugins';
    var watched, mine;
    var style = document.head.appendChild(document.createElement('style'));

    function getParams() {
        return new URLSearchParams(location.hash.split('?')[1]);
    }

    // The page follows its address.
    function setParams(params) {
        var query = params.toString();
        location.replace(location.hash.split('?')[0] + (query && '?' + query));
        update();
    }

    function open() {
        var params = getParams();
        params.delete('category');
        params.set(PARAM, '1');
        setParams(params);
    }

    function close() {
        var params = getParams();
        if (!params.has(PARAM)) return;
        params.delete(PARAM);
        setParams(params);
    }

    function onPress(chip, action) {
        chip.addEventListener('click', action);
        chip.addEventListener('keydown', function (e) {
            if (e.key !== 'Enter' && e.key !== ' ') return;
            e.preventDefault();
            action();
        });
    }

    function isActive(chip) {
        return chip.classList.contains('MuiChip-colorPrimary');
    }

    function setActive(chip, active, examples) {
        if (isActive(chip) === active) return;
        var example = examples.find(function (c) { return isActive(c) === active; });
        if (example) chip.className = example.className.replace(' Mui-focusVisible', '');
    }

    // Asks the server which plugins are mine, once each time the page is opened.
    function load(row) {
        mine = null;
        ApiClient.getJSON(ApiClient.getUrl('MyPluginsTab')).then(function (answer) {
            return {
                ids: answer.Plugins,
                message: answer.Repository ? 'No plugins found' : 'Choose your repository in the settings of the plugin My Plugins Tab'
            };
        }, function () {
            return { ids: [], message: 'Your repository could not be loaded' };
        }).then(function (result) {
            if (watched !== row) return;
            mine = result;
            update();
        });
    }

    // Hides all other plugins. The page does not know about it: as far as it can tell, category All is selected.
    function filter(on) {
        var css = '';
        if (on) {
            var links = ['none'].concat(mine ? mine.ids : []).map(function (id) { return 'a[href*="/plugins/' + id + '?"]'; }).join();
            css = '#pluginsPage .MuiGrid-item:not(:has(' + links + ')) { display: none; }';
            if (mine) {
                css += ' #pluginsPage .MuiGrid-container:not(:has(' + links + '))::after'
                    + ' { content: "' + mine.message + '"; width: 100%; padding: 32px 16px; text-align: center; }';
            }
        }
        if (style.textContent !== css) style.textContent = css;
    }

    function update() {
        var page = document.getElementById('pluginsPage');
        var line = page && page.querySelector('.MuiDivider-vertical');
        if (!line) return;

        var row = line.parentElement;
        // All, Available, Installed | All, Administration, General, Anime, Books, Live TV, Movies & Shows, Music, Subtitles, Other
        var chips = Array.from(row.children).filter(function (c) { return c.matches('.MuiChip-root:not(#myPluginsTab)'); });
        if (chips.length !== 13) return;

        var states = chips.slice(0, 3);
        var all = chips[3];
        var liveTv = chips[8];
        var tab = row.querySelector('#myPluginsTab');
        if (!tab) {
            tab = liveTv.cloneNode(true);
            tab.id = 'myPluginsTab';
            tab.querySelector('.MuiChip-label').textContent = LABEL;
            onPress(tab, open);
            onPress(all, close);
            all.after(tab);
            liveTv.style.display = 'none';
        }

        if (watched !== row) {
            watched = row;
            observer.observe(row, { subtree: true, attributes: true, attributeFilter: [ 'class' ] });
            load(row);
        }

        var params = getParams();
        var category = !!params.get('category');
        var selected = params.has(PARAM) && !category;
        // Another category was clicked. The page has to be done with the address first.
        if (params.has(PARAM) && category) setTimeout(close);

        setActive(tab, selected, states);
        setActive(all, !selected && !category && !chips.slice(4).some(isActive), states);
        filter(selected);
    }

    var observer = new MutationObserver(update);
    observer.observe(document.body, { subtree: true, childList: true });

    // The address can also change without a change on the page, for example by clicking Plugins in the menu.
    ['pushState', 'replaceState'].forEach(function (name) {
        var original = history[name];
        history[name] = function () {
            original.apply(this, arguments);
            queueMicrotask(update);
        };
    });
    window.addEventListener('popstate', update);
})();
