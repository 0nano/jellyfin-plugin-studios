/* Jellyfin Studios - studio detail page. Served at /Studios/page/{id}. */
(function () {
    'use strict';

    function getToken() {
        try {
            var creds = JSON.parse(localStorage.getItem('jellyfin_credentials'));
            var servers = (creds && creds.Servers) || [];
            var best = null;
            servers.forEach(function (server) {
                if (server.AccessToken && (!best || String(server.DateLastAccessed || '') > String(best.DateLastAccessed || ''))) {
                    best = server;
                }
            });
            return best ? best.AccessToken : null;
        } catch (e) {
            return null;
        }
    }

    function getStudioId() {
        var parts = window.location.pathname.split('/');
        return parts[parts.length - 1];
    }

    function itemCard(item, token) {
        var card = document.createElement('div');
        card.className = 'itemCard';

        var hasImage = item.imageTags && item.imageTags.Primary;
        if (hasImage) {
            var img = document.createElement('img');
            img.src = '/Items/' + item.id + '/Images/Primary?maxWidth=300&tag=' + item.imageTags.Primary + '&api_key=' + token;
            img.alt = item.name;
            card.appendChild(img);
        } else {
            var fallback = document.createElement('div');
            fallback.className = 'itemFallback';
            fallback.textContent = item.name;
            card.appendChild(fallback);
        }

        var name = document.createElement('div');
        name.className = 'itemName';
        name.textContent = item.name;
        card.appendChild(name);

        card.addEventListener('click', function () {
            window.location.href = '/web/#!/item?id=' + item.id;
        });
        return card;
    }

    function fill(containerId, items, token) {
        var container = document.getElementById(containerId);
        container.innerHTML = '';
        if (!items || !items.length) {
            var empty = document.createElement('p');
            empty.className = 'empty';
            empty.textContent = 'Nothing here yet.';
            container.appendChild(empty);
            return;
        }
        items.forEach(function (item) {
            container.appendChild(itemCard(item, token));
        });
    }

    var token = getToken();
    var id = getStudioId();
    if (!token || !id) {
        document.getElementById('studioName').textContent = 'Unable to authenticate, please sign in from the web interface first.';
        return;
    }

    fetch('/Studios/' + id, { headers: { 'X-Emby-Token': token } })
        .then(function (response) {
            if (!response.ok) {
                throw new Error('HTTP ' + response.status);
            }
            return response.json();
        })
        .then(function (studio) {
            document.title = studio.name;
            document.getElementById('studioName').textContent = studio.name;
            var badge = document.getElementById('logoBadge');
            badge.textContent = studio.logoText || '';
            badge.style.background = studio.logoColor || '#3f3f3f';
            fill('movies', studio.movies, token);
            fill('series', studio.series, token);
        })
        .catch(function () {
            document.getElementById('studioName').textContent = 'Unable to load this studio.';
        });
})();
