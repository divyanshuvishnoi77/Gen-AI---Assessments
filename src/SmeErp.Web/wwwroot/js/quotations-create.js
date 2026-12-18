// Mirrors Application/Quotations/QuotationCalculator (2dp, AwayFromZero).
(function () {
    function roundMoney(value) {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    function calculateLine(qty, unitPrice, discountPercent, gstPercent) {
        const gross = roundMoney(qty * unitPrice);
        const discount = roundMoney(gross * (discountPercent / 100));
        const taxable = roundMoney(gross - discount);
        const tax = roundMoney(taxable * (gstPercent / 100));
        const total = roundMoney(taxable + tax);
        return { gross, discount, taxable, tax, total };
    }

    function parseNum(input) {
        const v = parseFloat(input.value);
        return isNaN(v) ? 0 : v;
    }

    function reindexLines() {
        const rows = document.querySelectorAll('#lines-body .line-row');
        rows.forEach((row, index) => {
            row.dataset.index = index;
            row.querySelectorAll('[name^="Lines["]').forEach((el) => {
                const field = el.getAttribute('name').replace(/Lines\[\d+\]/, `Lines[${index}]`);
                el.setAttribute('name', field);
            });
        });
    }

    function updateTotals() {
        let discountSum = 0;
        let subtotalSum = 0;
        let taxSum = 0;

        document.querySelectorAll('#lines-body .line-row').forEach((row) => {
            const qty = parseNum(row.querySelector('.qty-input'));
            const price = parseNum(row.querySelector('.price-input'));
            const disc = parseNum(row.querySelector('.disc-input'));
            const gst = parseNum(row.querySelector('.gst-input'));
            const calc = calculateLine(qty, price, disc, gst);
            row.querySelector('.line-total').textContent = calc.total.toFixed(2);
            discountSum += calc.discount;
            subtotalSum += calc.taxable;
            taxSum += calc.tax;
        });

        discountSum = roundMoney(discountSum);
        subtotalSum = roundMoney(subtotalSum);
        taxSum = roundMoney(taxSum);
        const grand = roundMoney(subtotalSum + taxSum);

        const root = document.getElementById('totals-preview');
        if (!root) return;
        root.querySelector('[data-total="discount"]').textContent = discountSum.toFixed(2);
        root.querySelector('[data-total="subtotal"]').textContent = subtotalSum.toFixed(2);
        root.querySelector('[data-total="tax"]').textContent = taxSum.toFixed(2);
        root.querySelector('[data-total="grand"]').textContent = grand.toFixed(2);
    }

    function bindRow(row) {
        row.querySelectorAll('input').forEach((el) => el.addEventListener('input', updateTotals));
        const productSelect = row.querySelector('.product-select');
        productSelect?.addEventListener('change', () => {
            const opt = productSelect.selectedOptions[0];
            if (!opt || !opt.dataset.price) return;
            row.querySelector('.price-input').value = opt.dataset.price;
            row.querySelector('.gst-input').value = opt.dataset.gst;
            updateTotals();
        });
        row.querySelector('.remove-line')?.addEventListener('click', () => {
            const body = document.getElementById('lines-body');
            if (body.querySelectorAll('.line-row').length <= 1) return;
            row.remove();
            reindexLines();
            updateTotals();
        });
    }

    document.getElementById('add-line')?.addEventListener('click', () => {
        const tpl = document.getElementById('line-row-template');
        const clone = tpl.content.cloneNode(true);
        const row = clone.querySelector('.line-row');
        document.getElementById('lines-body').appendChild(clone);
        const added = document.querySelector('#lines-body .line-row:last-child');
        reindexLines();
        bindRow(added);
        updateTotals();
    });

    document.querySelectorAll('#lines-body .line-row').forEach(bindRow);
    updateTotals();
})();