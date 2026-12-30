# Calculator CI

Push в master репозитория XIRTAX-7/Calculator направляется на Linux-раннер с меткой studio403-linux (сохранена также calculator-docker). Для ручного запуска через Actions → Run workflow и для pull request используется ubuntu-latest на GitHub. Не направляйте код из внешних PR в локальный контейнер.

## Подключение

Нужны Docker Desktop в режиме Linux, GitHub CLI с правами администратора репозитория и PowerShell 7.2+. Из корня проекта выполните:

~~~powershell
./tools/runner/register.ps1
docker compose -f tools/runner/compose.yaml logs --tail 10
~~~

Если в сети требуется прокси, укажите RUNNER_PROXY в tools/runner/.env перед созданием контейнера. Не храните там токены. Регистрация выполняется через gh с одноразовым токеном. Контейнер не получает Docker-сокет и каталоги компьютера.

## Обслуживание

Для паузы используйте docker compose -f tools/runner/compose.yaml stop, для возобновления — start. Регистрация сохраняется при перезапуске контейнера. После его удаления запустите register.ps1 заново, предварительно убедившись, что старый раннер не занят. Скрипт заменяет регистрацию calculator-linux.

Образ закреплён по digest. Обновления самого GitHub Actions Runner включены. Для смены образа обновите digest и пересоздайте контейнер в период простоя. Для окончательного отключения удалите регистрацию в GitHub Settings → Actions → Runners и выполните docker compose -f tools/runner/compose.yaml down.
