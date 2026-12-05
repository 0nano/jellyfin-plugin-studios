/* Jellyfin Studios - home page section. Injected into the web client index.html. */
(function () {
    'use strict';

    if (window.__jellyfinStudiosHomeLoaded) {
        return;
    }
    window.__jellyfinStudiosHomeLoaded = true;

    var SECTION_CLASS = 'jellyfinStudiosSection';
    var CARD_CLASS = 'jellyfinStudioCard';

    function api() {
        return window.ApiClient;
    }

    function isReady() {
        try {
            return !!(api() && api().getCurrentUserId && api().getCurrentUserId());
        } catch (e) {
            return false;
        }
    }

    function buildCard(studio) {
        var card = document.createElement('div');
        card.className = CARD_CLASS;
        card.title = studio.name;
        card.style.cssText = 'width:150px;height:150px;flex:0 0 auto;border-radius:12px;cursor:pointer;' +
            'display:flex;align-items:center;justify-content:center;text-align:center;' +
            'color:#fff;font-size:2.2em;font-weight:bold;letter-spacing:1px;' +
            'background:' + (studio.logoColor || '#3f3f3f') + ';user-select:none;';
        card.textContent = studio.logoText || '';
        card.addEventListener('click', function () {
            window.location.href = api().getUrl('Studios/page/' + studio.id);
        });
        return card;
    }

    function buildSection(studios) {
        var section = document.createElement('div');
        section.className = SECTION_CLASS + ' homeSection';
        section.style.marginBottom = '2em';

        var title = document.createElement('h2');
        title.className = 'sectionTitle';
        title.textContent = 'Studios';
        section.appendChild(title);

        var row = document.createElement('div');
        row.style.cssText = 'display:flex;flex-wrap:wrap;gap:1em;';
        studios.forEach(function (studio) {
            row.appendChild(buildCard(studio));
        });
        section.appendChild(row);
        return section;
    }

    function ensureInContainer(container) {
        if (!container || container.querySelector('.' + SECTION_CLASS)) {
            return;
        }

        api().ajax({
            type: 'GET',
            url: api().getUrl('Studios'),
            dataType: 'json'
        }).then(function (overview) {
            var studios = overview && overview.enabled !== false ? (overview.studios || []) : [];
            if (!studios.length || !document.contains(container)) {
                return;
            }
            if (container.querySelector('.' + SECTION_CLASS)) {
                return;
            }
            container.appendChild(buildSection(studios));
        }).catch(function () {
            /* home page keeps working without the section */
        });
    }

    function ensureInView(view) {
        if (!view || !view.querySelectorAll) {
            return;
        }
        if (view.classList && view.classList.contains('sections')) {
            ensureInContainer(view);
            return;
        }
        Array.prototype.forEach.call(view.querySelectorAll('.sections'), ensureInContainer);
    }

    var pending = false;
    function ensureAll() {
        if (pending) {
            return;
        }
        pending = true;
        setTimeout(function () {
            pending = false;
            Array.prototype.forEach.call(document.querySelectorAll('.sections'), ensureInContainer);
        }, 250);
    }

    function start() {
        document.addEventListener('viewshow', function (event) {
            ensureInView(event.target);
        });
        if (window.MutationObserver) {
            var observer = new MutationObserver(ensureAll);
            observer.observe(document.body, { childList: true, subtree: true });
        }
        ensureAll();
    }

    function poll() {
        if (isReady()) {
            start();
        } else {
            setTimeout(poll, 500);
        }
    }

    poll();
})();
