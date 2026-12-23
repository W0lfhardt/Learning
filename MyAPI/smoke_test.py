"""Local HTTP smoke test against the explicit in-memory demo mode."""
import json
import os
import socket
import subprocess
import time
import urllib.error
import urllib.request

with socket.socket() as sock:
    sock.bind(("127.0.0.1", 0))
    port = sock.getsockname()[1]
base = f"http://127.0.0.1:{port}/api/products"
env = {**os.environ, "DemoMode": "true", "ASPNETCORE_ENVIRONMENT": "Development"}
with subprocess.Popen(
    ["dotnet", "run", "--project", "MyAPI.csproj", "--no-build", "--no-launch-profile", "--urls", f"http://127.0.0.1:{port}"],
    env=env, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL
) as process:
    try:
        def request(method="GET", path="", data=None):
            body = None if data is None else json.dumps(data).encode()
            req = urllib.request.Request(base + path, data=body, method=method, headers={"Content-Type": "application/json"})
            try:
                response = urllib.request.urlopen(req, timeout=5)
            except urllib.error.HTTPError as error:
                response = error
            with response:
                raw = response.read()
                return response.code, json.loads(raw) if raw else None

        for _ in range(60):
            try:
                assert request() == (200, [])
                break
            except (OSError, urllib.error.URLError):
                if process.poll() is not None:
                    raise RuntimeError("API stopped before becoming ready")
                time.sleep(0.5)
        else:
            raise RuntimeError("API did not start")
        code, product = request("POST", data={"name": "Demo product", "price": 12.5}); assert code == 201
        product_id = product["id"]
        assert request(path=f"/{product_id}") == (200, product)
        assert request(path="?name=demo")[1] == [product]
        assert request(path="?minPrice=20")[1] == []
        assert request(path="?pageSize=0")[0] == 200
        assert request(path="?minPrice=20&maxPrice=10")[0] == 400
        assert request("POST", data={"name": "", "price": 0})[0] == 400
        assert request("PUT", f"/{product_id}", {"name": "Updated", "price": 10})[0] == 204
        assert request(path=f"/{product_id}")[1]["name"] == "Updated"
        assert request("DELETE", f"/{product_id}")[0] == 204
        assert request(path=f"/{product_id}")[0] == 404
        assert request("DELETE", f"/{product_id}")[0] == 404
        print("HTTP smoke test passed")
    finally:
        process.terminate()
        try:
            process.wait(timeout=10)
        except subprocess.TimeoutExpired:
            process.kill()
