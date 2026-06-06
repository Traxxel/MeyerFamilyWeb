window.xxxyyyzzzApi = {
    async send(url, method, body) {
        const response = await fetch(url, {
            method,
            credentials: "include",
            headers: body ? { "Content-Type": "application/json" } : {},
            body: body ? JSON.stringify(body) : undefined
        });

        const text = await response.text();

        return {
            ok: response.ok,
            status: response.status,
            text,
            errorCode: response.headers.get("X-Error-Code") ?? ""
        };
    }
};
